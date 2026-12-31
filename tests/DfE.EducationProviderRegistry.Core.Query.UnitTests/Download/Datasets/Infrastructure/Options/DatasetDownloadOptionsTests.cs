using System.ComponentModel.DataAnnotations;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure.Options;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Download.Datasets.Infrastructure.Options;

public sealed class DatasetDownloadOptionsTests
{
    [Fact]
    public void SectionName_HasExpectedValue()
    {
        // act/assert
        Assert.Equal("DatasetDownload", DatasetDownloadOptions.SectionName);
    }

    [Fact]
    public void Defaults_SetsExpectedTempSubfolderName()
    {
        // arrange
        DatasetDownloadOptions sut = new();

        // act/assert
        Assert.Equal("dfe-epr-datasets", sut.TempSubfolderName);
    }

    [Fact]
    public void Validation_DefaultInstance_IsValid()
    {
        // arrange
        DatasetDownloadOptions sut = new();
        ValidationContext context = new(sut);
        List<ValidationResult> results = [];

        // act
        bool isValid =
            Validator.TryValidateObject(
                sut, context, results, validateAllProperties: true);

        // assert
        Assert.True(isValid);
        Assert.Empty(results);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validation_MissingOrWhitespaceTempSubfolderName_FailsRequiredValidation(string? value)
    {
        // arrange
        DatasetDownloadOptions sut = new()
        {
            TempSubfolderName = value!
        };

        ValidationContext context = new(sut);
        List<ValidationResult> results = [];

        // act
        bool isValid =
            Validator.TryValidateObject(
                sut, context, results, validateAllProperties: true);

        // assert
        Assert.False(isValid);
        ValidationResult result = Assert.Single(results);
        Assert.Contains(nameof(DatasetDownloadOptions.TempSubfolderName), result.MemberNames);
    }
}
