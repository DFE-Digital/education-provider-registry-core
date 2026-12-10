using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.UseCases.Response;

public sealed class SearchDownloadResponse
{
    public SearchDownloadResponse()
    {
    }

    public SearchDownloadResponse(DatasetFile? downloadedFile)
    {
        DownloadedFile = downloadedFile;
    }

    public DatasetFile? DownloadedFile { get; init; }
}
