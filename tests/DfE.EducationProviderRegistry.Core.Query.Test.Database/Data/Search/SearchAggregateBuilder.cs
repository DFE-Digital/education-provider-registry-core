using System.Reflection;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;

namespace DfE.EducationProviderRegistry.Core.Query.Test.Database.Data.Search;

public sealed class SearchAggregateBuilder
{
    private static int _searchAggregateIdCounter = 100_000;
    private static int _provierIdCounter = 1000;

    private readonly SearchAggregate _searchAggregate;

    public SearchAggregateBuilder()
    {
        _searchAggregate = new SearchAggregate
        {
            SearchAggregateId = long.Parse(Interlocked.Increment(ref _searchAggregateIdCounter).ToString()),
            ProviderId = GenerateUniqueProviderId(),
            ProviderName = "Test Establishment",
            ProviderAddress = "1 Test Street, Test Town, Test County, TE1 1ST",
            LocalAuthorityName = "Test Authority",
            ProviderCategory = "Establishment",
            ProviderTypeName = "Multi-Academy Trust"
        };
    }

    public SearchAggregateBuilder WithUrn(int urn) => WithProviderId(urn);
    public SearchAggregateBuilder WithGroupId(int id) => WithProviderId(id);

    public SearchAggregateBuilder WithGroupName(string name)
    {
        _searchAggregate.GroupName = name;
        return this;
    }

    public SearchAggregateBuilder WithGroupUid(string uid)
    {
        _searchAggregate.GroupUid = uid;
        return this;
    }

    // provider id must be a unique 4-7 character numeric else it'll fail to insert
    public SearchAggregateBuilder WithProviderId(int id)
    {
        _searchAggregate.ProviderId = id.ToString();
        return this;
    }

    public SearchAggregateBuilder WithProviderName(string name)
    {
        _searchAggregate.ProviderName = name;
        return this;
    }

    public SearchAggregateBuilder WithEstablishment() => WithProviderCategory("Establishment");
    public SearchAggregateBuilder WithGroup() => WithProviderCategory("Group");

    public SearchAggregateBuilder WithProviderCategory(string category)
    {
        _searchAggregate.ProviderCategory = category;
        return this;
    }

    public SearchAggregateBuilder WithLaEstab(string value)
    {
        _searchAggregate.LaEstab = value;
        return this;
    }
    public SearchAggregateBuilder WithDfeNumber(string value)
    {
        _searchAggregate.DfeNumber = value;
        return this;
    }

    public SearchAggregateBuilder WithLocalAuthorityName(string localAuthorityName)
    {
        _searchAggregate.LocalAuthorityName = localAuthorityName;

        return this;
    }

    public SearchAggregateBuilder WithAddress(string address)
    {
        _searchAggregate.ProviderAddress = address;
        return this;
    }

    public SearchAggregateBuilder WithPostcode(string value)
    {
        _searchAggregate.Postcode = value;
        return this;
    }

    public SearchAggregateBuilder WithTown(string value)
    {
        _searchAggregate.Town = value;
        return this;
    }

    public SearchAggregateBuilder WithCounty(string county)
    {
        _searchAggregate.County = county;
        return this;
    }

    public SearchAggregateBuilder WithProviderTypeName(string name)
    {
        _searchAggregate.ProviderTypeName = name;
        return this;
    }

    public SearchAggregateBuilder WithUkprn(string ukprn)
    {
        _searchAggregate.UkProviderReferenceNumber = ukprn;
        return this;
    }

    public SearchAggregateBuilder WithCompaniesHouseNumber(string value)
    {
        _searchAggregate.CompaniesHouseNumber = value;
        return this;
    }

    public SearchAggregateBuilder WithAcademyCount(int count)
    {
        _searchAggregate.AcademyCounts = count;
        return this;
    }

    public SearchAggregateBuilder WithSen(params string[] values)
    {
        _searchAggregate.Sen = [.. values];
        return this;
    }

    public SearchAggregateBuilder WithOpenedDate(DateOnly? date)
    {
        _searchAggregate.OpenedDate = date;
        return this;
    }

    public SearchAggregateBuilder WithClosedDate(DateOnly? date)
    {
        _searchAggregate.ClosedDate = date;
        return this;
    }

    public SearchAggregateBuilder WithMinimumAge(int min)
    {
        _searchAggregate.AgeLow = min;
        return this;
    }

    public SearchAggregateBuilder WithMaximumAge(int max)
    {
        _searchAggregate.AgeHigh = max;
        return this;
    }

    public SearchAggregateBuilder WithDiocese(string requestedDiocese)
    {
        _searchAggregate.Diocese = requestedDiocese;
        return this;
    }

    public SearchAggregateBuilder SetValue(string property, string value)
    {
        if (string.IsNullOrWhiteSpace(property))
        {
            throw new ArgumentException(
                "Property cannot be null or whitespace.",
                nameof(property));
        }

        PropertyInfo? propertyInfo =
            _searchAggregate.GetType().GetProperty(property) ??
                throw new ArgumentException($"Property '{property}' does not exist on {nameof(SearchAggregate)}.", nameof(property));

        if (!propertyInfo.CanWrite)
        {
            throw new ArgumentException(
                $"Property '{property}' is read-only.",
                nameof(property));
        }

        propertyInfo.SetValue(_searchAggregate, value);

        return this;
    }

    public SearchAggregate Build() => _searchAggregate;

    public static SearchAggregateBuilder Create() => new();

    private static string GenerateUniqueProviderId() => Interlocked.Increment(ref _provierIdCounter).ToString();
}
