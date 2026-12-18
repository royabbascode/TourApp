using System.Text.RegularExpressions;

namespace TourApp.Service.Validators
{
    public static class AuthValidator
    {
        public const int MinPasswordLength = 8;
        public const int MaxPasswordLength = 64;
        public const int MaxEmailLength = 256;

        private static readonly Regex EmailRegex = new(
            @"^[A-Za-z0-9._%+\-]+@[A-Za-z0-9\-]+(\.[A-Za-z0-9\-]+)*\.[A-Za-z]{2,}$",
            RegexOptions.Compiled);

        public static string? ValidateFullName(string? fullName) =>
            NameValidator.ValidatePersonName(fullName, "Tam ad");

        public static string? ValidateEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return "E-poçt boş ola bilməz";

            email = email.Trim();

            if (email.Length > MaxEmailLength)
                return $"E-poçt {MaxEmailLength} simvoldan çox ola bilməz";

            if (email.Contains("..") || !EmailRegex.IsMatch(email))
                return "E-poçt formatı yanlışdır";

            return null;
        }

        public static string? ValidatePassword(string? password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return "Şifrə boş ola bilməz";

            if (password.Any(char.IsWhiteSpace))
                return "Şifrədə boşluq ola bilməz";

            if (password.Length < MinPasswordLength)
                return $"Şifrə ən azı {MinPasswordLength} simvol olmalıdır";

            if (password.Length > MaxPasswordLength)
                return $"Şifrə {MaxPasswordLength} simvoldan çox ola bilməz";

            if (!password.Any(char.IsUpper))
                return "Şifrədə ən azı 1 böyük hərf olmalıdır";

            if (!password.Any(char.IsLower))
                return "Şifrədə ən azı 1 kiçik hərf olmalıdır";

            if (!password.Any(char.IsDigit))
                return "Şifrədə ən azı 1 rəqəm olmalıdır";

            if (!password.Any(IsSpecialChar))
                return "Şifrədə ən azı 1 xüsusi simvol olmalıdır (məsələn ! @ # $ %)";

            return null;
        }

        public static string? ValidateConfirmPassword(string? password, string? confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(confirmPassword))
                return "Şifrənin təsdiqi boş ola bilməz";

            if (!string.Equals(password, confirmPassword, StringComparison.Ordinal))
                return "Şifrələr uyğun gəlmir";

            return null;
        }

        private static bool IsSpecialChar(char c) => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c);
    }
}
