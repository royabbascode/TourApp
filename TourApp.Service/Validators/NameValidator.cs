using TourApp.Service.Helpers;

namespace TourApp.Service.Validators
{
    public static class NameValidator
    {
        public const int MaxLength = 100;
        private const string AzerbaijaniLetters = "əƏıİöÖüÜçÇşŞğĞ";

        public static string? ValidatePersonName(string? name, string label)
        {
            if (string.IsNullOrWhiteSpace(name))
                return $"{label} boş ola bilməz";

            var normalized = TextHelper.Normalize(name);

            if (normalized.Length > MaxLength)
                return $"{label} {MaxLength} simvoldan çox ola bilməz";

            if (!normalized.All(c => c == ' ' || IsAllowedChar(c)))
                return $"{label} yalnız hərf, defis və apostrofdan ibarət ola bilər";

            var parts = normalized.Split(' ');

            if (parts.Length < 2)
                return $"{label} həm ad, həm soyaddan ibarət olmalıdır";

            if (parts.Any(p => !p.Any(IsLetter)))
                return $"{label} yalnız hərf, defis və apostrofdan ibarət ola bilər";

            return null;
        }

        private static bool IsLetter(char c) =>
            (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || AzerbaijaniLetters.Contains(c);

        private static bool IsAllowedChar(char c) =>
            IsLetter(c) || c == '-' || c == '\'' || c == '’';
    }
}
