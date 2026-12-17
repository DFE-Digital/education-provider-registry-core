using System.ComponentModel.DataAnnotations;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Search.Infrastructure.Options;

public sealed class SearchDownloadOptions
{
    public const string SectionName = "SearchDownload";

    [Required]
    public required string FileDownloadProfileKey { get; set; }

    [Required]
    public string TempSubfolderName { get; set; } = "dfe-epr-search-datasets";
}
