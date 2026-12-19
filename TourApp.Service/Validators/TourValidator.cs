using TourApp.Service.Helpers;

namespace TourApp.Service.Validators
{
    public static class TourValidator
    {
        public const int MaxTextLength = 100;
        public const decimal MaxPrice = 100000m;
        public const int MaxCapacity = 1000;
        public const int MaxYearsAhead = 5;

        public static string? ValidateName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "Tur adı boş ola bilməz";
            if (TextHelper.Normalize(name).Length > MaxTextLength)
                return $"Tur adı {MaxTextLength} simvoldan çox ola bilməz";
            if (!name.Any(char.IsLetter))
                return "Tur adında ən azı bir hərf olmalıdır";
            return null;
        }

        public static string? ValidateDestination(string? destination)
        {
            if (string.IsNullOrWhiteSpace(destination))
                return "Təyinat yeri boş ola bilməz";
            if (TextHelper.Normalize(destination).Length > MaxTextLength)
                return $"Təyinat yeri {MaxTextLength} simvoldan çox ola bilməz";
            if (!destination.Any(char.IsLetter))
                return "Təyinat yerində ən azı bir hərf olmalıdır";
            return null;
        }

        public static string? ValidateStartDate(DateTime startDate)
        {
            var date = startDate.Date;
            if (date < DateTime.Today)
                return "Başlama tarixi keçmişdə ola bilməz";
            if (date > DateTime.Today.AddYears(MaxYearsAhead))
                return $"Başlama tarixi bu gündən {MaxYearsAhead} ildən çox sonra ola bilməz";
            return null;
        }

        public static string? ValidatePrice(decimal price)
        {
            if (price <= 0)
                return "Qiymət 0-dan böyük olmalıdır";
            if (price > MaxPrice)
                return $"Qiymət {MaxPrice} AZN-dən çox ola bilməz";
            if (decimal.Round(price, 2) != price)
                return "Qiymət ən çox 2 onluq rəqəmə malik ola bilər";
            return null;
        }

        public static string? ValidateCapacity(int capacity)
        {
            if (capacity <= 0)
                return "Tutum 0-dan böyük olmalıdır";
            if (capacity > MaxCapacity)
                return $"Tutum {MaxCapacity}-dən çox ola bilməz";
            return null;
        }

        public static string? ValidatePriceRange(decimal? minPrice, decimal? maxPrice)
        {
            if (minPrice < 0)
                return "Minimum qiymət mənfi ola bilməz";
            if (maxPrice < 0)
                return "Maksimum qiymət mənfi ola bilməz";
            if (minPrice.HasValue && maxPrice.HasValue && minPrice > maxPrice)
                return "Minimum qiymət maksimumdan böyük ola bilməz";
            
            return null;
        }

        public static string? ValidateDateRange(DateTime? fromDate, DateTime? toDate)
        {
            if (fromDate.HasValue && toDate.HasValue && fromDate.Value.Date > toDate.Value.Date)
                return "Başlanğıc tarixi son tarixdən böyük ola bilməz";
            return null;
        }

        public static string? ValidateTopCount(int topCount)
        {
            if (topCount <= 0)
                return "Say 0-dan böyük olmalıdır";

            return null;
        }
    }
}
