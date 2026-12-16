using System.Buffers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.CsvExporter;

public sealed class PostgresCsvExporter : IPostgresCsvExporter
{
    private const string ConnectionStringKey = "eprweb_dotnet_db_connection";
    private const string CopyQueryTemplate = "COPY ({0}) TO STDOUT WITH CSV HEADER";
    private const int BufferSize = 32 * 1024;

    private readonly IConfiguration _configuration;
    private readonly ILogger<PostgresCsvExporter>? _logger;

    public PostgresCsvExporter(
        IConfiguration configuration,
        ILogger<PostgresCsvExporter>? logger = null)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        _configuration = configuration;
        _logger = logger;
    }

    public async Task ExportAsync(
        string outputPath,
        string query,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(outputPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(query);

        string connectionString =
            _configuration[ConnectionStringKey]
            ?? throw new InvalidOperationException(
                $"Configuration value '{ConnectionStringKey}' is missing.");

        string? directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        char[] buffer = ArrayPool<char>.Shared.Rent(BufferSize);

        try
        {
            await using NpgsqlConnection connection = new(connectionString);
            await connection.OpenAsync(cancellationToken);

            await using FileStream fileStream =
                new(
                    outputPath,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.None,
                    BufferSize,
                    useAsync: true);

            await using StreamWriter writer = new(fileStream);

            string copyQuery = string.Format(CopyQueryTemplate, query);

            using NpgsqlCopyTextReader reader =
                await connection
                    .BeginTextExportAsync(copyQuery, cancellationToken);

            while (true)
            {
                int charsRead =
                    await reader.ReadAsync(
                        buffer.AsMemory(0, BufferSize),
                        cancellationToken);

                if (charsRead == 0)
                {
                    break;
                }

                await writer.WriteAsync(buffer.AsMemory(0, charsRead), cancellationToken);
            }

            await writer.FlushAsync(cancellationToken);
        }
        catch
        {
            TryDeletePartialFile(outputPath);
            throw;
        }
        finally
        {
            ArrayPool<char>.Shared.Return(buffer);
        }
    }

    private void TryDeletePartialFile(string outputPath)
    {
        if (!File.Exists(outputPath))
        {
            return;
        }

        try
        {
            File.Delete(outputPath);
        }
        catch (Exception ex) when
            (ex is IOException or UnauthorizedAccessException)
        {
            _logger?.LogWarning(
                ex,
                "Failed to delete partial CSV export file '{OutputPath}' during error cleanup.",
                outputPath);
        }
    }
}
