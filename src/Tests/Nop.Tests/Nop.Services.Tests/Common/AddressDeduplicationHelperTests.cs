using FluentAssertions;
using Nop.Core.Domain.Common;
using Nop.Services.Common;
using NUnit.Framework;

namespace Nop.Tests.Nop.Services.Tests.Common;

[TestFixture]
public class AddressDeduplicationHelperTests
{
    private const string _themeMetadata = "Метод оплаты: Картой; Доставить заказ: В ближайшее время; " +
                                          "При отсутствии товара: Связаться и согласовать замену";

    [Test]
    public void ShouldDetectThemeMetadata()
    {
        AddressDeduplicationHelper.IsThemeMetadata(_themeMetadata).Should().BeTrue();
        AddressDeduplicationHelper.IsThemeMetadata("Промокод: TEST").Should().BeTrue();
        AddressDeduplicationHelper.IsThemeMetadata("  ").Should().BeFalse();
        AddressDeduplicationHelper.IsThemeMetadata("Apt. 119").Should().BeFalse();
    }

    [Test]
    public void ShouldMatchAddressesWhenOnlyThemeMetadataDiffers()
    {
        var existing = CreateAddress(address2: "Метод оплаты: Наличными");
        var submitted = CreateAddress(address2: _themeMetadata);

        Matches(existing, submitted).Should().BeTrue();
    }

    [Test]
    public void ShouldNotMatchAddressesWithDifferentRealAddress2()
    {
        var existing = CreateAddress(address2: "Apt. 119");
        var submitted = CreateAddress(address2: "Apt. 120");

        Matches(existing, submitted).Should().BeFalse();
    }

    [Test]
    public void ShouldNotOverwriteRealAddress2WithThemeMetadata()
    {
        var existing = CreateAddress(address2: "Apt. 119");
        var submitted = CreateAddress(address2: _themeMetadata);

        Matches(existing, submitted).Should().BeFalse();
    }

    [Test]
    public void ShouldIgnoreCaseAndRepeatedWhitespaceWhenComparing()
    {
        var existing = CreateAddress(firstName: "John", address1: "21 West 52nd Street");
        var submitted = CreateAddress(firstName: "  JOHN ", address1: "21   West 52nd   Street");

        Matches(existing, submitted).Should().BeTrue();
    }

    [Test]
    public void ShouldRespectRealAddress2WhenSubmittedValueIsNotMetadata()
    {
        var existing = CreateAddress(address2: "Apt. 119");
        var submitted = CreateAddress(address2: " apt.   119 ");

        Matches(existing, submitted).Should().BeTrue();
    }

    [Test]
    public void ShouldRefreshThemeMetadata()
    {
        var address = CreateAddress(address2: "Метод оплаты: Наличными");

        AddressDeduplicationHelper.RefreshThemeMetadata(address, _themeMetadata).Should().BeTrue();
        address.Address2.Should().Be(_themeMetadata);
    }

    [Test]
    public void ShouldNotRefreshWhenAddress2IsNotMetadata()
    {
        var address = CreateAddress(address2: "Apt. 119");

        AddressDeduplicationHelper.RefreshThemeMetadata(address, "Apt. 120").Should().BeFalse();
        address.Address2.Should().Be("Apt. 119");
    }

    private static bool Matches(Address existing, Address submitted)
    {
        return AddressDeduplicationHelper.Matches(existing,
            submitted.FirstName, submitted.LastName, submitted.PhoneNumber, submitted.Email,
            submitted.FaxNumber, submitted.Company, submitted.Address1, submitted.Address2,
            submitted.City, submitted.County, submitted.StateProvinceId, submitted.ZipPostalCode,
            submitted.CountryId, submitted.CustomAttributes);
    }

    private static Address CreateAddress(string firstName = "John", string address1 = "21 West 52nd Street",
        string address2 = null)
    {
        return new Address
        {
            FirstName = firstName,
            LastName = "Smith",
            PhoneNumber = "12345678",
            Email = "john@example.com",
            Address1 = address1,
            Address2 = address2,
            City = "New York",
            StateProvinceId = 1,
            CountryId = 1
        };
    }
}
