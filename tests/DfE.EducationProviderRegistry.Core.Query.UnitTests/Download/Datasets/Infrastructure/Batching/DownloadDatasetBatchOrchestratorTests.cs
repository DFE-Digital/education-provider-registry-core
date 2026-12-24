using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured.Options;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure.Batching;
using DfE.EducationProviderRegistry.Core.Query.UnitTests.Download.Datasets.Infrastructure.Batching.TestDoubles;
using Microsoft.Extensions.Options;
using Moq;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Download.Datasets.Infrastructure.Batching;

public sealed class DownloadDatasetBatchOrchestratorTests
{
    private static ConfiguredSpecificationProfile CreateProfile(params string[] selectedColumns) =>
        new()
        {
            SelectedColumns = selectedColumns
        };

    [Fact]
    public void Constructor_NullProfilesOptions_ThrowsArgumentNullException()
    {
        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(() =>
                new DownloadDatasetBatchOrchestrator(
                    profilesOptions: null!,
                    exporters: []));

        Assert.Equal("profilesOptions", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullExporters_ThrowsArgumentNullException()
    {
        Mock<IOptionsSnapshot<Dictionary<string, ConfiguredSpecificationProfile>>> optionsMock =
            ProfilesOptionsTestDouble.Mock();

        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() =>
            new DownloadDatasetBatchOrchestrator(
                profilesOptions: optionsMock.Object,
                exporters: null!));

        Assert.Equal("exporters", exception.ParamName);
    }

    [Fact]
    public void OrchestrateBatches_NullFileNameKeys_ThrowsArgumentNullException()
    {
        Mock<IOptionsSnapshot<Dictionary<string, ConfiguredSpecificationProfile>>> optionsMock =
            ProfilesOptionsTestDouble.Mock();

        DownloadDatasetBatchOrchestrator sut = new(optionsMock.Object, []);

        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() =>
            sut.OrchestrateBatches(null!, new DateTime(2026, 12, 23)));

        Assert.Equal("fileNameKeys", exception.ParamName);
    }

    [Fact]
    public void OrchestrateBatches_EmptyFileNameKeys_ReturnsEmptyDictionary()
    {
        Mock<IOptionsSnapshot<Dictionary<string, ConfiguredSpecificationProfile>>> optionsMock =
            ProfilesOptionsTestDouble.Mock();
        Mock<IDatasetBatchExporter> exporter = DatasetBatchExporterTestDouble.Mock();

        DownloadDatasetBatchOrchestrator sut = new(
            optionsMock.Object,
            [exporter.Object]);

        IReadOnlyDictionary<IDatasetBatchExporter, IReadOnlyList<DatasetProfileExportItem>> result =
            sut.OrchestrateBatches([], new DateTime(2026, 12, 23));

        Assert.Empty(result);
        exporter.VerifyNoOtherCalls();
    }

    [Fact]
    public void OrchestrateBatches_MissingProfile_ThrowsInvalidOperationException()
    {
        Mock<IOptionsSnapshot<Dictionary<string, ConfiguredSpecificationProfile>>> optionsMock =
            ProfilesOptionsTestDouble.Mock();
        Mock<IDatasetBatchExporter> exporter = DatasetBatchExporterTestDouble.Mock();

        DownloadDatasetBatchOrchestrator sut = new(optionsMock.Object, [exporter.Object]);

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
            sut.OrchestrateBatches(["missing-key"], new DateTime(2026, 12, 23)));

        Assert.Contains("missing-key", exception.Message, StringComparison.Ordinal);
        Assert.Contains("FileDownloadProfiles", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void OrchestrateBatches_NullProfileEntry_ThrowsInvalidOperationException()
    {
        Dictionary<string, ConfiguredSpecificationProfile> profiles = new()
        {
            ["null-key"] = null!
        };

        Mock<IOptionsSnapshot<Dictionary<string, ConfiguredSpecificationProfile>>> optionsMock =
            ProfilesOptionsTestDouble.Mock(profiles);
        Mock<IDatasetBatchExporter> exporter = DatasetBatchExporterTestDouble.Mock();

        DownloadDatasetBatchOrchestrator sut = new(optionsMock.Object, [exporter.Object]);

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
            sut.OrchestrateBatches(["null-key"], new DateTime(2026, 12, 23)));

        Assert.Contains("null-key", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void OrchestrateBatches_NoMatchingExporter_ThrowsInvalidOperationException()
    {
        ConfiguredSpecificationProfile profile = CreateProfile("URN");
        Dictionary<string, ConfiguredSpecificationProfile> profiles = new()
        {
            ["est-key"] = profile
        };

        Mock<IOptionsSnapshot<Dictionary<string, ConfiguredSpecificationProfile>>> optionsMock =
            ProfilesOptionsTestDouble.Mock(profiles);
        Mock<IDatasetBatchExporter> exporter =
            DatasetBatchExporterTestDouble.MockMatching(profile, canHandle: false);

        DownloadDatasetBatchOrchestrator sut = new(optionsMock.Object, [exporter.Object]);

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
            sut.OrchestrateBatches(["est-key"], new DateTime(2026, 12, 23)));

        Assert.Contains("est-key", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void OrchestrateBatches_GroupsItemsByMatchingExporter_CaseInsensitiveKeysAndFormattedCsvNames()
    {
        // arrange
        ConfiguredSpecificationProfile groupProfile = CreateProfile("GroupName");
        ConfiguredSpecificationProfile establishmentProfile = CreateProfile("URN");

        Dictionary<string, ConfiguredSpecificationProfile> profiles = new()
        {
            ["group-csv"] = groupProfile,
            ["est-csv"] = establishmentProfile,
            ["contacts-csv"] = establishmentProfile
        };

        Mock<IOptionsSnapshot<Dictionary<string, ConfiguredSpecificationProfile>>> optionsMock =
            ProfilesOptionsTestDouble.Mock(profiles);

        Mock<IDatasetBatchExporter> groupExporter =
            DatasetBatchExporterTestDouble.MockRouting(
                new Dictionary<ConfiguredSpecificationProfile, bool>
                {
                    [groupProfile] = true,
                    [establishmentProfile] = false
                });

        Mock<IDatasetBatchExporter> establishmentExporter =
            DatasetBatchExporterTestDouble.MockRouting(
                new Dictionary<ConfiguredSpecificationProfile, bool>
                {
                    [groupProfile] = false,
                    [establishmentProfile] = true
                });

        DownloadDatasetBatchOrchestrator sut = new(
            optionsMock.Object,
            [groupExporter.Object, establishmentExporter.Object]);

        DateTime downloadDate = new(2026, 12, 23, 14, 30, 0, DateTimeKind.Utc);

        // act
        IReadOnlyDictionary<IDatasetBatchExporter, IReadOnlyList<DatasetProfileExportItem>> result =
            sut.OrchestrateBatches(["GROUP-CSV", "est-csv", "CONTACTS-CSV"], downloadDate);

        // assert
        Assert.Equal(2, result.Count);

        IReadOnlyList<DatasetProfileExportItem> groupItems = result[groupExporter.Object];
        DatasetProfileExportItem item = Assert.Single(groupItems);
        Assert.Equal("GROUP-CSV", item.FileNameKey);
        Assert.Equal("GROUP-CSV_20261223.csv", item.CsvFileName);

        IReadOnlyList<DatasetProfileExportItem> estItems = result[establishmentExporter.Object];
        Assert.Collection(
            estItems,
            first =>
            {
                Assert.Equal("est-csv", first.FileNameKey);
                Assert.Equal("est-csv_20261223.csv", first.CsvFileName);
            },
            second =>
            {
                Assert.Equal("CONTACTS-CSV", second.FileNameKey);
                Assert.Equal("CONTACTS-CSV_20261223.csv", second.CsvFileName);
            });
    }

    [Fact]
    public void OrchestrateBatches_UsesFirstMatchingExporterInRegistrationOrder()
    {
        // arrange
        ConfiguredSpecificationProfile profile = CreateProfile("GroupName");
        Dictionary<string, ConfiguredSpecificationProfile> profiles = new()
        {
            ["group-csv"] = profile
        };

        Mock<IOptionsSnapshot<Dictionary<string, ConfiguredSpecificationProfile>>> optionsMock =
            ProfilesOptionsTestDouble.Mock(profiles);

        Mock<IDatasetBatchExporter> firstExporter =
            DatasetBatchExporterTestDouble.MockMatching(profile, canHandle: true);

        Mock<IDatasetBatchExporter> secondExporter =
            DatasetBatchExporterTestDouble.Mock(MockBehavior.Loose);
        secondExporter.Setup(e => e.CanHandle(profile)).Returns(true);

        DownloadDatasetBatchOrchestrator sut = new(
            optionsMock.Object,
            [firstExporter.Object, secondExporter.Object]);

        // act
        IReadOnlyDictionary<IDatasetBatchExporter, IReadOnlyList<DatasetProfileExportItem>> result =
            sut.OrchestrateBatches(["group-csv"], new DateTime(2026, 12, 23));

        // assert
        Assert.Single(result);
        Assert.True(result.ContainsKey(firstExporter.Object));
        Assert.False(result.ContainsKey(secondExporter.Object));
        secondExporter.Verify(e => e.CanHandle(It.IsAny<ConfiguredSpecificationProfile>()), Times.Never);
    }
}
