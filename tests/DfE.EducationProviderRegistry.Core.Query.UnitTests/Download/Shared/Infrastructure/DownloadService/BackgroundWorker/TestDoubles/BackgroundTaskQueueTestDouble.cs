using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.DownloadQueue;
using Moq;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Download.Shared.Infrastructure.DownloadService.BackgroundWorker.TestDoubles;

public static class BackgroundTaskQueueTestDouble
{
    public static Mock<IBackgroundTaskQueue> Mock() => new();

    public static Mock<IBackgroundTaskQueue> ForSequence(
        params Func<CancellationToken, ValueTask<Func<IServiceProvider, CancellationToken, ValueTask>>>[] steps)
    {
        Mock<IBackgroundTaskQueue> mock = Mock();
        Queue<Func<CancellationToken, ValueTask<Func<IServiceProvider, CancellationToken, ValueTask>>>> queue = new(steps);

        mock.Setup(taskQueue => taskQueue.DequeueAsync(It.IsAny<CancellationToken>()))
            .Returns<CancellationToken>(token =>
            {
                if (queue.Count == 0)
                {
                    return WaitForCancellationAsync(token);
                }

                return queue.Dequeue()(token);
            });

        return mock;
    }

    private static async ValueTask<Func<IServiceProvider, CancellationToken, ValueTask>> WaitForCancellationAsync(
        CancellationToken cancellationToken)
    {
        await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
        throw new OperationCanceledException(cancellationToken);
    }
}

