using Nop.Core.Domain.Common;

namespace Nop.Services.Common;

/// <summary>
/// Helper used to compare customer addresses when looking for an existing
/// address instead of creating a duplicate one.
/// </summary>
/// <remarks>
/// The Gurmanchik one-step checkout stores order-specific UI choices (payment
/// method, delivery time, missing-item policy, promo code and comment) in
/// <see cref="Address.Address2"/>. These values change from order to order and
/// therefore must not be treated as part of the customer's address identity.
/// Real values of Address2 are still compared when they are not theme metadata.
/// </remarks>
public static class AddressDeduplicationHelper
{
    /// <summary>
    /// Markers used by the theme when writing UI choices into Address2
    /// </summary>
    private static readonly string[] _themeMetadataMarkers =
    [
        "Метод оплаты:",
        "Доставить заказ:",
        "При отсутствии товара:",
        "Промокод:",
        "Комментарий к заказу:"
    ];

    /// <summary>
    /// Gets a value indicating whether the passed Address2 value contains
    /// order-specific data written by the theme instead of a real second
    /// address line.
    /// </summary>
    /// <param name="address2">Address2 value</param>
    /// <returns>True if the value looks like theme metadata; otherwise false</returns>
    public static bool IsThemeMetadata(string address2)
    {
        if (string.IsNullOrWhiteSpace(address2))
            return false;

        return _themeMetadataMarkers.Any(marker => address2.Contains(marker, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Compares an existing address with the submitted address values.
    /// String values are trimmed, have repeated whitespace collapsed and are
    /// compared case-insensitively. If the submitted Address2 is theme
    /// metadata, it is ignored (unless the existing address contains real
    /// Address2 data); the caller is expected to refresh it afterwards.
    /// </summary>
    public static bool Matches(Address address,
        string firstName, string lastName, string phoneNumber, string email,
        string faxNumber, string company, string address1, string address2,
        string city, string county, int? stateProvinceId, string zipPostalCode,
        int? countryId, string customAttributes)
    {
        if (address == null)
            return false;

        if (!ValuesEqual(address.FirstName, firstName) ||
            !ValuesEqual(address.LastName, lastName) ||
            !ValuesEqual(address.PhoneNumber, phoneNumber) ||
            !ValuesEqual(address.Email, email) ||
            !ValuesEqual(address.FaxNumber, faxNumber) ||
            !ValuesEqual(address.Company, company) ||
            !ValuesEqual(address.Address1, address1) ||
            !ValuesEqual(address.City, city) ||
            !ValuesEqual(address.County, county) ||
            !IdsEqual(address.StateProvinceId, stateProvinceId) ||
            !ValuesEqual(address.ZipPostalCode, zipPostalCode) ||
            !IdsEqual(address.CountryId, countryId) ||
            !ValuesEqual(address.CustomAttributes, customAttributes))
            return false;

        if (IsThemeMetadata(address2))
        {
            //do not merge theme metadata into an address that contains a real
            //second address line, otherwise that real data would be lost
            return string.IsNullOrWhiteSpace(address.Address2) || IsThemeMetadata(address.Address2);
        }

        return ValuesEqual(address.Address2, address2);
    }

    /// <summary>
    /// Updates the transient theme data stored in Address2 without changing the
    /// rest of the address. This keeps the customer's address book clean while
    /// the order snapshot still receives the values of the current order.
    /// </summary>
    /// <param name="address">Existing customer address</param>
    /// <param name="address2">Submitted Address2 value</param>
    /// <returns>True if the address was changed and has to be saved</returns>
    public static bool RefreshThemeMetadata(Address address, string address2)
    {
        if (address == null || !IsThemeMetadata(address2))
            return false;

        if (string.Equals(address.Address2, address2, StringComparison.Ordinal))
            return false;

        address.Address2 = address2;
        return true;
    }

    private static bool ValuesEqual(string left, string right)
    {
        return string.Equals(Normalize(left), Normalize(right), StringComparison.OrdinalIgnoreCase);
    }

    private static bool IdsEqual(int? left, int? right)
    {
        return (left ?? 0) == (right ?? 0);
    }

    private static string Normalize(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        //split on any whitespace (including non-breaking spaces) and join with
        //a single regular space
        return string.Join(' ', value.Split((char[])null, StringSplitOptions.RemoveEmptyEntries));
    }
}
