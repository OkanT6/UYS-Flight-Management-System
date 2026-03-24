// ============================================================================
// 3️⃣ Helpers/PhoneHelper.cs (🆕 YENİ - Static Helper)
// ============================================================================

namespace IdentityService.API.Helpers;

public static class PhoneHelper
{
    public static bool IsValidTurkishPhone(string phone)
    {
        var digits = new string(phone.Where(char.IsDigit).ToArray());

        return digits.Length switch
        {
            10 when digits.StartsWith("5") => true,          // 5XX XXX XX XX
            11 when digits.StartsWith("05") => true,         // 05XX XXX XX XX  
            12 when digits.StartsWith("905") => true,        // 905XX XXX XX XX
            _ => false
        };
    }

    public static string Normalize(string phone)
    {
        var digits = new string(phone.Where(char.IsDigit).ToArray());

        if (digits.StartsWith("90") && digits.Length == 12)
            return digits;
        if (digits.StartsWith("0") && digits.Length == 11)
            return "9" + digits;
        if (digits.Length == 10)
            return "90" + digits;

        return digits;
    }

    public static string Mask(string phone)
    {
        if (phone.Length < 4) return "****";
        return $"***{phone[^4..]}";
    }
}