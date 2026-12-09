using DfE.EducationProviderRegistry.Core.Query.Establishments.Persistence.Mappers;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Establishments.Persistence.Mappers;

public sealed class EstablishmentReadModelToEstablishmentDetailsModelMapperTests
{
    private readonly EstablishmentReadModelToEstablishmentDetailsModelMapper _mapper;

    public EstablishmentReadModelToEstablishmentDetailsModelMapperTests()
    {
        _mapper = new();
    }

    [Fact]
    public void Map_WithNullDto_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _mapper.Map(null!));
    }
}
