using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.BackgroundWorker;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.DownloadQueue;
using DfE.EducationProviderRegistry.Core.Query.UnitTests.Download.Shared.Infrastructure.DownloadService.BackgroundWorker.TestDoubles;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Download.Shared.Infrastructure.DownloadService.BackgroundWorker;

public sealed class QueuedHostedServiceTests
{
    private sealed record LoggedEntry(LogLevel Level, string Message, Exception? Exception);

    private sealed class RecordingLogger<T> : ILogger<T>
    {
        public List<LoggedEntry> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter) =>
            Entries.Add(new LoggedEntry(logLevel, formatter(state, exception), exception));
    }

    private sealed class AsyncDisposableMarker : IAsyncDisposable
    {
        public bool IsDisposedAsync { get; private set; }

        public ValueTask DisposeAsync()
        {
            IsDisposedAsync = true;
            return ValueTask.CompletedTask;
        }
    }

    private static ServiceProvider CreateServiceProvider(Action<IServiceCollection>? configure = null)
    {
        ServiceCollection services = new();
        services.AddScoped<AsyncDisposableMarker>();
        configure?.Invoke(services);
        return services.BuildServiceProvider(validateScopes: true);
    }

    [Fact]
    public void Constructor_NullArguments_ThrowArgumentNullException()
    {
        // arrange
        ServiceProvider provider = CreateServiceProvider();
        RecordingLogger<QueuedHostedService> logger = new();
        Mock<IBackgroundTaskQueue> queue = BackgroundTaskQueueTestDouble.Mock();

        // act & assert
        Assert.Equal(
            "taskQueue",
            Assert.Throws<ArgumentNullException>(() =>
                new QueuedHostedService(null!, provider, logger)).ParamName);
        Assert.Equal(
            "serviceProvider",
            Assert.Throws<ArgumentNullException>(() =>
                new QueuedHostedService(queue.Object, null!, logger)).ParamName);
        Assert.Equal(
            "logger",
            Assert.Throws<ArgumentNullException>(() =>
                new QueuedHostedService(queue.Object, provider, null!)).ParamName);
    }

    [Fact]
    public async Task StopAsync_AllowsInFlightWorkItemToDrainWithNonCancelledTokenAndDisposesScopeAsync()
    {
        // arrange
        TaskCompletionSource workStarted = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource releaseWork = new(TaskCreationOptions.RunContinuationsAsynchronously);

        CancellationToken observedWorkToken = default;
        bool observedMarkerDisposedBeforeCompletion = false;
        AsyncDisposableMarker? resolvedMarker = null;

        ValueTask WorkItem(IServiceProvider scopedProvider, CancellationToken token) =>
            ExecuteWorkItemAsync(scopedProvider, token);

        async ValueTask ExecuteWorkItemAsync(IServiceProvider scopedProvider, CancellationToken token)
        {
            observedWorkToken = token;
            resolvedMarker = scopedProvider.GetRequiredService<AsyncDisposableMarker>();
            workStarted.TrySetResult();

            await releaseWork.Task;
            observedMarkerDisposedBeforeCompletion = resolvedMarker.IsDisposedAsync;
        }

        Mock<IBackgroundTaskQueue> taskQueue = BackgroundTaskQueueTestDouble.ForSequence(
            _ => ValueTask.FromResult<Func<IServiceProvider, CancellationToken, ValueTask>>(WorkItem));

        await using ServiceProvider serviceProvider = CreateServiceProvider();
        RecordingLogger<QueuedHostedService> logger = new();
        QueuedHostedService sut = new(taskQueue.Object, serviceProvider, logger);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // act
        await sut.StartAsync(cancellationToken);
        await workStarted.Task.WaitAsync(TimeSpan.FromSeconds(5), cancellationToken);

        Task stopTask = sut.StopAsync(cancellationToken);
        releaseWork.TrySetResult();
        await stopTask.WaitAsync(TimeSpan.FromSeconds(5), cancellationToken);

        // assert
        Assert.False(observedWorkToken.IsCancellationRequested);
        Assert.Equal(CancellationToken.None, observedWorkToken);
        Assert.NotNull(resolvedMarker);
        Assert.False(observedMarkerDisposedBeforeCompletion);
        Assert.True(resolvedMarker.IsDisposedAsync);
        Assert.Contains(logger.Entries, entry =>
            entry.Message.Contains("stopping", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task ExecuteAsync_WhenWorkItemThrows_LogsErrorAndContinuesProcessingNextItemAsync()
    {
        // arrange
        InvalidOperationException boom = new("export failed");
        TaskCompletionSource secondWorkCompleted = new(TaskCreationOptions.RunContinuationsAsynchronously);

        Mock<IBackgroundTaskQueue> taskQueue = BackgroundTaskQueueTestDouble.ForSequence(
            _ => ValueTask.FromResult<Func<IServiceProvider, CancellationToken, ValueTask>>(
                (_, _) => ValueTask.FromException(boom)),
            _ => ValueTask.FromResult<Func<IServiceProvider, CancellationToken, ValueTask>>(
                (_, _) =>
                {
                    secondWorkCompleted.TrySetResult();
                    return ValueTask.CompletedTask;
                }));

        await using ServiceProvider serviceProvider = CreateServiceProvider();
        RecordingLogger<QueuedHostedService> logger = new();
        QueuedHostedService sut = new(taskQueue.Object, serviceProvider, logger);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // act
        await sut.StartAsync(cancellationToken);
        await secondWorkCompleted.Task.WaitAsync(TimeSpan.FromSeconds(5), cancellationToken);
        await sut.StopAsync(cancellationToken);

        // assert
        LoggedEntry errorEntry = Assert.Single(logger.Entries, entry => entry.Level == LogLevel.Error);
        Assert.Same(boom, errorEntry.Exception);
    }

    [Fact]
    public async Task StopAsync_DuringRetryBackoff_CancelsDelayAndExitsCleanlyAsync()
    {
        // arrange
        InvalidOperationException dequeueException = new("broker unavailable");
        TaskCompletionSource dequeueAttempted = new(TaskCreationOptions.RunContinuationsAsynchronously);

        Mock<IBackgroundTaskQueue> taskQueue =
            BackgroundTaskQueueTestDouble.ForSequence(
                _ =>
                {
                    dequeueAttempted.TrySetResult();
                    return ValueTask.FromException<Func<IServiceProvider, CancellationToken, ValueTask>>(dequeueException);
                });

        await using ServiceProvider serviceProvider = CreateServiceProvider();
        RecordingLogger<QueuedHostedService> logger = new();
        QueuedHostedService sut = new(taskQueue.Object, serviceProvider, logger);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // act
        await sut.StartAsync(cancellationToken);
        await dequeueAttempted.Task.WaitAsync(TimeSpan.FromSeconds(5), cancellationToken);
        await sut.StopAsync(cancellationToken).WaitAsync(TimeSpan.FromSeconds(10), cancellationToken);

        // assert
        LoggedEntry errorEntry = Assert.Single(logger.Entries, entry => entry.Level == LogLevel.Error);
        Assert.Same(dequeueException, errorEntry.Exception);
    }
}
