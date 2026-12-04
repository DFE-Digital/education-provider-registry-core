using System;
using System.Collections.Generic;
using System.Text;
using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Shared;
using DfE.EducationProviderRegistry.Core.Query.Groups.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Shared;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Groups.Application.Model;

public sealed class GovernorTests
{
    [Fact]
    public void Constructor_GivenNullId_ShouldThrowArgumentNullException()
    {
        // Arrange
        GovernanceIdentifier id = null!;
        Name name = NameTestDoubles.Create();
        string role = "Trustee";
        int roleOrder = 40;
        DateOnly startDate = new(2024, 01, 01);

        Func<Governor> construct = () =>
            new Governor(
                id,
                name,
                role,
                roleOrder,
                startDate);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(construct);
    }

    [Fact]
    public void Constructor_GivenNullName_ShouldThrowArgumentNullException()
    {
        // Arrange
        GovernanceIdentifier id = GovernanceIdentifierTestDoubles.Create();
        Name name = null!;
        string role = "Trustee";
        int roleOrder = 40;
        DateOnly startDate = new(2024, 01, 01);

        Func<Governor> construct = () =>
            new Governor(
                id,
                name,
                role,
                roleOrder,
                startDate);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(construct);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_GivenInvalidRole_ShouldThrowArgumentException(string? role)
    {
        // Arrange
        GovernanceIdentifier id = GovernanceIdentifierTestDoubles.Create();
        Name name = NameTestDoubles.Create();
        int roleOrder = 40;
        DateOnly startDate = new(2024, 01, 01);

        Func<Governor> construct = () =>
            new Governor(
                id,
                name,
                role!,
                roleOrder,
                startDate);

        // Act & Assert
        Assert.ThrowsAny<ArgumentException>(construct);
    }

    [Fact]
    public void Constructor_GivenValidArguments_ShouldSetProperties()
    {
        // Arrange
        GovernanceIdentifier id = GovernanceIdentifierTestDoubles.Create();
        Name name = NameTestDoubles.Create();
        string role = "Chief Financial Officer";
        int roleOrder = 70;
        string title = "Mrs";
        string appointedBy = "Appointed by academy members";
        DateOnly startDate = new(2024, 01, 01);
        DateOnly endDate = new(2028, 01, 01);

        // Act
        Governor governor = new(
            id,
            name,
            role,
            roleOrder,
            startDate,
            endDate,
            title,
            appointedBy);

        // Assert
        Assert.Equal(id, governor.Id);
        Assert.Equal(name, governor.Name);
        Assert.Equal(role, governor.Role);
        Assert.Equal(roleOrder, governor.RoleOrder);
        Assert.Equal(title, governor.Title);
        Assert.Equal(appointedBy, governor.AppointedBy);
        Assert.Equal(startDate, governor.StartDate);
        Assert.Equal(endDate, governor.EndDate);
    }

    [Fact]
    public void Constructor_GivenOptionalArgumentsNotProvided_ShouldSetPropertiesToNull()
    {
        // Arrange
        GovernanceIdentifier id = GovernanceIdentifierTestDoubles.Create();
        Name name = NameTestDoubles.Create();
        string role = "Trustee";
        int roleOrder = 40;
        DateOnly startDate = new(2024, 01, 01);

        // Act
        Governor governor = new(
            id,
            name,
            role,
            roleOrder,
            startDate);

        // Assert
        Assert.Null(governor.Title);
        Assert.Null(governor.AppointedBy);
        Assert.Null(governor.EndDate);
    }

    [Fact]
    public void Equality_GivenSameValues_ShouldBeEqual()
    {
        // Arrange
        GovernanceIdentifier id = GovernanceIdentifierTestDoubles.Create();
        Name name = NameTestDoubles.Create();
        string role = "Trustee";
        int roleOrder = 40;
        string title = "Mr";
        string appointedBy = "Appointed by academy members";
        DateOnly startDate = new(2024, 01, 01);
        DateOnly endDate = new(2028, 01, 01);

        Governor first = new(
            id,
            name,
            role,
            roleOrder,
            startDate,
            endDate,
            title,
            appointedBy);

        Governor second = new(
            id,
            name,
            role,
            roleOrder,
            startDate,
            endDate,
            title,
            appointedBy);

        // Act & Assert
        Assert.Equal(first, second);
    }

    [Fact]
    public void Equality_GivenDifferentId_ShouldNotBeEqual()
    {
        // Arrange
        Governor first = new(
            GovernanceIdentifierTestDoubles.Create("1234567"),
            NameTestDoubles.Create(),
            "Trustee",
            40,
            new DateOnly(2024, 01, 01));

        Governor second = new(
            GovernanceIdentifierTestDoubles.Create("7654321"),
            NameTestDoubles.Create(),
            "Trustee",
            40,
            new DateOnly(2024, 01, 01));

        // Act & Assert
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_GivenDifferentName_ShouldNotBeEqual()
    {
        // Arrange
        Governor first = new(
            GovernanceIdentifierTestDoubles.Create(),
            NameTestDoubles.Create("Name1"),
            "Trustee",
            40,
            new DateOnly(2024, 01, 01));

        Governor second = new(
            GovernanceIdentifierTestDoubles.Create(),
            NameTestDoubles.Create("Name2"),
            "Trustee",
            40,
            new DateOnly(2024, 01, 01));

        // Act & Assert
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_GivenDifferentRole_ShouldNotBeEqual()
    {
        // Arrange
        Governor first = new(
            GovernanceIdentifierTestDoubles.Create(),
            NameTestDoubles.Create(),
            "Trustee",
            40,
            new DateOnly(2024, 01, 01));

        Governor second = new(
            GovernanceIdentifierTestDoubles.Create(),
            NameTestDoubles.Create(),
            "Accounting Officer",
            40,
            new DateOnly(2024, 01, 01));

        // Act & Assert
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_GivenDifferentRoleOrder_ShouldNotBeEqual()
    {
        // Arrange
        Governor first = new(
            GovernanceIdentifierTestDoubles.Create(),
            NameTestDoubles.Create(),
            "Trustee",
            40,
            new DateOnly(2024, 01, 01));

        Governor second = new(
            GovernanceIdentifierTestDoubles.Create(),
            NameTestDoubles.Create(),
            "Trustee",
            50,
            new DateOnly(2024, 01, 01));

        // Act & Assert
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_GivenDifferentStartDate_ShouldNotBeEqual()
    {
        // Arrange
        Governor first = new(
            GovernanceIdentifierTestDoubles.Create(),
            NameTestDoubles.Create(),
            "Trustee",
            40,
            new DateOnly(2024, 01, 01));

        Governor second = new(
            GovernanceIdentifierTestDoubles.Create(),
            NameTestDoubles.Create(),
            "Trustee",
            40,
            new DateOnly(2025, 01, 01));

        // Act & Assert
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_GivenDifferentEndDate_ShouldNotBeEqual()
    {
        // Arrange
        Governor first = new(
            GovernanceIdentifierTestDoubles.Create(),
            NameTestDoubles.Create(),
            "Trustee",
            40,
            new DateOnly(2024, 01, 01),
            new DateOnly(2028, 01, 01));

        Governor second = new(
            GovernanceIdentifierTestDoubles.Create(),
            NameTestDoubles.Create(),
            "Trustee",
            40,
            new DateOnly(2024, 01, 01),
            new DateOnly(2029, 01, 01));

        // Act & Assert
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_GivenDifferentTitle_ShouldNotBeEqual()
    {
        // Arrange
        Governor first = new(
            GovernanceIdentifierTestDoubles.Create(),
            NameTestDoubles.Create(),
            "Trustee",
            40,
            new DateOnly(2024, 01, 01),
            title: "Mr");

        Governor second = new(
            GovernanceIdentifierTestDoubles.Create(),
            NameTestDoubles.Create(),
            "Trustee",
            40,
            new DateOnly(2024, 01, 01),
            title: "Mrs");

        // Act & Assert
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_GivenDifferentAppointedBy_ShouldNotBeEqual()
    {
        // Arrange
        Governor first = new(
            GovernanceIdentifierTestDoubles.Create(),
            NameTestDoubles.Create(),
            "Trustee",
            40,
            new DateOnly(2024, 01, 01),
            appointedBy: "Appointed by academy members");

        Governor second = new(
            GovernanceIdentifierTestDoubles.Create(),
            NameTestDoubles.Create(),
            "Trustee",
            40,
            new DateOnly(2024, 01, 01),
            appointedBy: "Appointed by GB/board");

        // Act & Assert
        Assert.NotEqual(first, second);
    }
}
