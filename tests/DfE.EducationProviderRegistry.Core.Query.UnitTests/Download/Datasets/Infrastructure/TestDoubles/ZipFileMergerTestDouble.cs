using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Compression;
using Moq;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Download.Datasets.Infrastructure.TestDoubles;

public static class ZipFileMergerTestDouble
{
    public sealed class Capture
    {
        public DatasetFile? RenameSourceArchive { get; internal set; }
        public string? RenameTargetBaseName { get; internal set; }
        public string? MergeTargetBaseName { get; internal set; }
        public string? MergeTempSubfolderName { get; internal set; }
        public IReadOnlyList<DatasetFile>? MergeSourceArchives { get; internal set; }
    }

    public static Mock<IZipFileMerger> Mock() => new();

    public static Mock<IZipFileMerger> ForRename(DatasetFile renamed, Capture? capture = null)
    {
        Mock<IZipFileMerger> mock = Mock();

        mock.Setup(merger =>
            merger.RenameFileArchive(
                It.IsAny<DatasetFile>(),
                It.IsAny<string>()))
            .Callback<DatasetFile, string>((sourceArchive, targetBaseName) =>
            {
                if (capture is not null)
                {
                    capture.RenameSourceArchive = sourceArchive;
                    capture.RenameTargetBaseName = targetBaseName;
                }
            })
            .Returns(renamed);

        return mock;
    }

    public static Mock<IZipFileMerger> ForMerge(DatasetFile merged, Capture? capture = null)
    {
        Mock<IZipFileMerger> mock = Mock();

        mock.Setup(merger =>
            merger.MergeFilesAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<IReadOnlyList<DatasetFile>>(),
                It.IsAny<CancellationToken>()))
            .Callback<string, string, IReadOnlyList<DatasetFile>, CancellationToken>(
                (targetBaseName, tempSubfolderName, sourceArchives, _) =>
                {
                    if (capture is not null)
                    {
                        capture.MergeTargetBaseName = targetBaseName;
                        capture.MergeTempSubfolderName = tempSubfolderName;
                        capture.MergeSourceArchives = sourceArchives;
                    }
                })
            .ReturnsAsync(merged);

        return mock;
    }

    public static Mock<IZipFileMerger> ThrowingOnMerge(Exception ex, Capture? capture = null)
    {
        Mock<IZipFileMerger> mock = Mock();

        mock.Setup(merger =>
            merger.MergeFilesAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<IReadOnlyList<DatasetFile>>(),
                It.IsAny<CancellationToken>()))
            .Callback<string, string, IReadOnlyList<DatasetFile>, CancellationToken>(
                (targetBaseName, tempSubfolderName, sourceArchives, _) =>
                {
                    if (capture is not null)
                    {
                        capture.MergeTargetBaseName = targetBaseName;
                        capture.MergeTempSubfolderName = tempSubfolderName;
                        capture.MergeSourceArchives = sourceArchives;
                    }
                })
            .ThrowsAsync(ex);

        return mock;
    }
}
