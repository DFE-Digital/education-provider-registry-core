using System.ComponentModel.DataAnnotations;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure.Options;

public sealed class DatasetDownloadOptions
{
    public const string SectionName = "DatasetDownload";

    [Required]
    public string TempSubfolderName { get; set; } = "dfe-epr-datasets";
}
