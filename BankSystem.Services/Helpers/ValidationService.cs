using System.Globalization;
using System.Text.RegularExpressions;

namespace BankSystem.Services.Helpers;

/// <summary>
/// Provides helper methods for validation operations.
/// </summary>
internal static class ValidationService
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.IgnoreCase,
        TimeSpan.FromMilliseconds(250));

    /// <summary>
    /// Determines whether the specified email address is valid.
    /// </summary>
    /// <param name="email">The email address to validate.</param>
    /// <returns>true if the email is valid; otherwise, false.</returns>
    public static bool IsEmailValid(this string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        try
        {
            return EmailRegex.IsMatch(email);
        }
        catch (RegexMatchTimeoutException)
        {
            return false;
        }
    }

    /// <summary>
    /// Determines whether the specified currency code is valid.
    /// </summary>
    /// <param name="currencyCode">The currency code to validate.</param>
    /// <returns>true if the currency code is valid; otherwise, false.</returns>
    /// <summary>
    /// Determines whether the specified currency code is valid.
    /// </summary>
    /// <param name="currencyCode">The currency code to validate.</param>
    /// <returns>true if the currency code is valid; otherwise, false.</returns>
    public static bool IsCurrencyValid(this string currencyCode)
    {
        if (string.IsNullOrWhiteSpace(currencyCode) || currencyCode.Length != 3)
        {
            return false;
        }

        try
        {
            var regions = CultureInfo.GetCultures(CultureTypes.SpecificCultures)
                .Select(ci => new RegionInfo(ci.Name))
                .DistinctBy(ri => ri.ISOCurrencySymbol)
                .ToList();

            return regions.Any(r => r.ISOCurrencySymbol.Equals(currencyCode, StringComparison.OrdinalIgnoreCase));
        }
        catch (ArgumentException)
        {
            return false;
        }
    }
}

