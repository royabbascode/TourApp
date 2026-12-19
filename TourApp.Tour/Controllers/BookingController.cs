using TourApp.Domain.Enums;
using TourApp.Service.Interfaces;
using TourApp.Service.Validators;
using TourApp.Tour.Helpers;
using TourApp.Tour.Session;

namespace TourApp.Tour.Controllers
{
    public class BookingController
    {
        private readonly IBookingService _bookingService;
        private readonly ITourService _tourService;
        private readonly CurrentSession _session;

        public BookingController(IBookingService bookingService, ITourService tourService, CurrentSession session)
        {
            _bookingService = bookingService;
            _tourService = tourService;
            _session = session;
        }

        public void Create()
        {
            OutputHelper.Title("Yeni rezervasiya");

            while (true)
            {
                try
                {
                    var tours = _tourService.GetBookable();
                    if (tours.Count == 0)
                    {
                        OutputHelper.Info("Hazırda rezervasiya üçün uyğun tur yoxdur");
                        return;
                    }

                    TableHelper.PrintBookableTours(tours);

                    int tourId = InputHelper.ReadInt("Tur Id: ",
                        value => tours.Any(t => t.Id == value) ? null : "Siyahıda belə tur yoxdur. Siyahıdakı Id-lərdən birini yazın");
                    string customerName = InputHelper.ReadString("Müştərinin adı və soyadı: ", BookingValidator.ValidateCustomerName);
                    int seatCount = InputHelper.ReadInt("Yer sayı: ", BookingValidator.ValidateSeatCount);

                    var booking = _bookingService.Create(tourId, _session.UserId, customerName, seatCount);

                    OutputHelper.Success($"Rezervasiya yaradıldı. Id: {booking.Id}");
                    return;
                }
                catch (Exception ex)
                {
                    if (!ErrorHandler.Show(ex))
                        return;
                }
            }
        }

        public void ShowAll()
        {
            try
            {
                OutputHelper.Title("Bütün rezervasiyalar");

                var bookings = _bookingService.GetAll();
                if (bookings.Count == 0)
                {
                    OutputHelper.Info("Hələ heç bir rezervasiya yoxdur");
                    return;
                }

                TableHelper.PrintBookings(bookings);
            }
            catch (Exception ex)
            {
                ErrorHandler.Show(ex);
            }
        }

        public void ShowById()
        {
            OutputHelper.Title("Id ilə rezervasiya");

            while (true)
            {
                try
                {
                    if (!HasBookings())
                        return;

                    int id = InputHelper.ReadInt("Rezervasiya Id: ");

                    var booking = _bookingService.GetById(id);
                    TableHelper.PrintBookingDetails(booking);
                    return;
                }
                catch (Exception ex)
                {
                    if (!ErrorHandler.Show(ex))
                        return;
                }
            }
        }

        public void ShowByTour()
        {
            OutputHelper.Title("Turun rezervasiyaları");

            while (true)
            {
                try
                {
                    if (!HasBookings())
                        return;

                    TableHelper.PrintTours(_tourService.GetAll());

                    int tourId = InputHelper.ReadInt("Tur Id: ");

                    var bookings = _bookingService.GetBookingsByTour(tourId);
                    if (bookings.Count == 0)
                    {
                        OutputHelper.Info("Bu tur üçün rezervasiya yoxdur");
                        return;
                    }

                    TableHelper.PrintBookings(bookings);
                    return;
                }
                catch (Exception ex)
                {
                    if (!ErrorHandler.Show(ex))
                        return;
                }
            }
        }

        public void Search()
        {
            try
            {
                OutputHelper.Title("Rezervasiya axtarışı");

                if (!HasBookings())
                    return;

                string name = InputHelper.ReadString("Müştərinin adı (hissəsi də olar): ");

                var bookings = _bookingService.SearchBookings(name);
                if (bookings.Count == 0)
                {
                    OutputHelper.Info("Heç bir rezervasiya tapılmadı");
                    return;
                }

                TableHelper.PrintBookings(bookings);
            }
            catch (Exception ex)
            {
                ErrorHandler.Show(ex);
            }
        }

        public void Filter()
        {
            try
            {
                OutputHelper.Title("Rezervasiyaların filtri");

                if (!HasBookings())
                    return;

                Console.WriteLine("Tarix sahələrini boş buraxmaq olar (Enter).");

                int statusChoice = InputHelper.ReadInt("Status (0 - hamısı, 1 - aktiv, 2 - ləğv edilib): ",
                    value => value >= 0 && value <= 2 ? null : "0, 1 və ya 2 daxil edin");

                BookingStatus? status = null;
                if (statusChoice == 1)
                    status = BookingStatus.Active;
                else if (statusChoice == 2)
                    status = BookingStatus.Cancelled;

                DateTime? fromDate;
                DateTime? toDate;
                while (true)
                {
                    fromDate = InputHelper.ReadOptionalDate("Yaradılma tarixi (dən): ");
                    toDate = InputHelper.ReadOptionalDate("Yaradılma tarixi (ə qədər): ");

                    string? error = BookingValidator.ValidateDateRange(fromDate, toDate);
                    if (error == null)
                        break;
                    OutputHelper.Error(error);
                }

                int order = InputHelper.ReadInt("Yer sayına görə sıralama (1 - artan, 2 - azalan): ",
                    value => value == 1 || value == 2 ? null : "1 və ya 2 daxil edin");

                var bookings = _bookingService.FilterBookings(status, fromDate, toDate, order == 1);
                if (bookings.Count == 0)
                {
                    OutputHelper.Info("Bu şərtlərə uyğun rezervasiya tapılmadı");
                    return;
                }

                TableHelper.PrintBookings(bookings);
            }
            catch (Exception ex)
            {
                ErrorHandler.Show(ex);
            }
        }

        public void Update()
        {
            OutputHelper.Title("Rezervasiyanı yenilə");

            while (true)
            {
                try
                {
                    if (!HasBookings())
                        return;

                    int id = ChooseMyBooking(BookingStatus.Active);
                    if (id == 0)
                        return;

                    var booking = _bookingService.GetById(id);

                    Console.WriteLine("Dəyişmək istəmədiyiniz sahədə Enter basın.");

                    string customerName = InputHelper.ReadStringOrKeep("Müştərinin adı", booking.CustomerName,
                        BookingValidator.ValidateCustomerName);
                    int seatCount = InputHelper.ReadIntOrKeep("Yer sayı", booking.SeatCount,
                        BookingValidator.ValidateSeatCount);

                    bool changed = _bookingService.Update(id, _session.UserId, customerName, seatCount);

                    if (changed)
                        OutputHelper.Success("Rezervasiya yeniləndi");
                    else
                        OutputHelper.Info("Heç bir dəyişiklik edilmədi");
                    return;
                }
                catch (Exception ex)
                {
                    if (!ErrorHandler.Show(ex))
                        return;
                }
            }
        }

        public void Cancel()
        {
            OutputHelper.Title("Rezervasiyanı ləğv et");

            while (true)
            {
                try
                {
                    if (!HasBookings())
                        return;

                    int id = ChooseMyBooking(BookingStatus.Active);
                    if (id == 0)
                        return;

                    if (!InputHelper.Confirm("Rezervasiyanı ləğv etmək istəyirsiniz?"))
                    {
                        OutputHelper.Info("Əməliyyat ləğv edildi");
                        return;
                    }

                    bool cancelled = _bookingService.CancelBooking(id, _session.UserId);

                    if (cancelled)
                        OutputHelper.Success("Rezervasiya ləğv edildi, yerlər boşaldıldı");
                    else
                        OutputHelper.Info("Bu rezervasiya artıq ləğv edilib");
                    return;
                }
                catch (Exception ex)
                {
                    if (!ErrorHandler.Show(ex))
                        return;
                }
            }
        }

        public void Delete()
        {
            OutputHelper.Title("Rezervasiyanı sil");
            OutputHelper.Warning("Silinən rezervasiya siyahıdan tamamilə yox olur. Yalnız ləğv etmək istəyirsinizsə, 'Rezervasiyanı ləğv et' seçin.");

            while (true)
            {
                try
                {
                    if (!HasBookings())
                        return;

                    int id = ChooseMyBooking(null);
                    if (id == 0)
                        return;

                    if (!InputHelper.Confirm("Rezervasiyanı həmişəlik silmək istəyirsiniz?"))
                    {
                        OutputHelper.Info("Silinmə ləğv edildi");
                        return;
                    }

                    _bookingService.Delete(id, _session.UserId);

                    OutputHelper.Success("Rezervasiya silindi");
                    return;
                }
                catch (Exception ex)
                {
                    if (!ErrorHandler.Show(ex))
                        return;
                }
            }
        }

        private bool HasBookings()
        {
            if (_bookingService.GetAll().Count > 0)
                return true;

            OutputHelper.Info("Hələ heç bir rezervasiya yoxdur");
            return false;
        }

        private int ChooseMyBooking(BookingStatus? status)
        {
            var bookings = _bookingService.GetMyBookings(_session.UserId, status);

            if (bookings.Count == 0)
            {
                OutputHelper.Info("Sizin uyğun rezervasiyanız yoxdur");
                return 0;
            }

            TableHelper.PrintBookings(bookings);
            return InputHelper.ReadInt("Rezervasiya Id: ",
                value => bookings.Any(b => b.Id == value) ? null : "Siyahıda belə rezervasiya yoxdur. Siyahıdakı Id-lərdən birini yazın");
        }
    }
}
