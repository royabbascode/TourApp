using TourApp.Domain.Enums;

namespace TourApp.Service.Validators
{
    public static class BookingValidator
    {
        public const int MaxSeatCount = 1000;

        public static string? ValidateCustomerName(string? customerName) =>
            NameValidator.ValidatePersonName(customerName, "Müştəri adı");

        public static string? ValidateSeatCount(int seatCount)
        {
            if (seatCount <= 0)
                return "Yer sayı 0-dan böyük olmalıdır";
            if (seatCount > MaxSeatCount)
                return $"Yer sayı {MaxSeatCount}-dən çox ola bilməz";
            return null;
        }

        public static string? ValidateTourDate(DateTime tourStartDate)
        {
            if (tourStartDate.Date < DateTime.Today)
                return "Tur artıq keçib, rezervasiya etmək olmaz";
            return null;
        }

        public static string? ValidateStatus(BookingStatus? status)
        {
            if (status.HasValue && !Enum.IsDefined(status.Value))
                return "Yanlış status seçilib";
            return null;
        }

        public static string? ValidateDateRange(DateTime? fromDate, DateTime? toDate) =>
            TourValidator.ValidateDateRange(fromDate, toDate);
    }
}
