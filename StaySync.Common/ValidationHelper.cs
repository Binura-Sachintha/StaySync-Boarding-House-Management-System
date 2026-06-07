using System.Text.RegularExpressions;

namespace StaySync.Common;

public static partial class ValidationHelper
{
    [GeneratedRegex(@"^(\d{9}[VX]|\d{12})$", RegexOptions.IgnoreCase)]
    private static partial Regex NicRegex();

    [GeneratedRegex(@"^07\d{8}$")]
    private static partial Regex PhoneRegex();

    public static bool IsValidNic(string? nic)
    {
        return !string.IsNullOrWhiteSpace(nic) && NicRegex().IsMatch(nic.Trim());
    }

    public static bool IsValidPhone(string? phone)
    {
        return !string.IsNullOrWhiteSpace(phone) && PhoneRegex().IsMatch(phone.Trim());
    }

    public static bool IsNotEmpty(string? value)
    {
        return !string.IsNullOrWhiteSpace(value);
    }
}
