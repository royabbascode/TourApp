using TourApp.Service.Exceptions;
using TourApp.Service.Interfaces;
using TourApp.Service.Validators;
using TourApp.Tour.Helpers;
using TourEntity = TourApp.Domain.Entities.Tour;

namespace TourApp.Tour.Controllers
{
    public class TourController
    {
        private readonly ITourService _tourService;

        public TourController(ITourService tourService)
        {
            _tourService = tourService;
        }

        public void ShowAll()
        {
            try
            {
                OutputHelper.Title("Bütün turlar");

                var tours = _tourService.GetAll();
                TableHelper.PrintTours(tours);
            }
            catch (Exception ex)
            {
                ErrorHandler.Show(ex);
            }
        }

        public void ShowById()
        {
            try
            {
                OutputHelper.Title("Id ilə tur");

                var tour = AskTour();
                TableHelper.PrintTours(new[] { tour });
            }
            catch (Exception ex)
            {
                ErrorHandler.Show(ex);
            }
        }

        public void Search()
        {
            try
            {
                OutputHelper.Title("Tur axtarışı");

                string keyword = InputHelper.ReadString("Axtarış sözü (ad və ya təyinat yeri): ");

                var tours = _tourService.Search(keyword);
                TableHelper.PrintTours(tours);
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
                OutputHelper.Title("Turların filtri");
                Console.WriteLine("Lazım olmayan sahəni boş buraxın (Enter).");

                string? destination = InputHelper.ReadString("Təyinat yeri: ");

                decimal? minPrice;
                decimal? maxPrice;
                while (true)
                {
                    minPrice = InputHelper.ReadOptionalDecimal("Minimum qiymət: ");
                    maxPrice = InputHelper.ReadOptionalDecimal("Maksimum qiymət: ");

                    string? error = TourValidator.ValidatePriceRange(minPrice, maxPrice);
                    if (error == null)
                        break;
                    OutputHelper.Error(error);
                }

                DateTime? fromDate;
                DateTime? toDate;
                while (true)
                {
                    fromDate = InputHelper.ReadOptionalDate("Başlama tarixi (dən): ");
                    toDate = InputHelper.ReadOptionalDate("Başlama tarixi (ə qədər): ");

                    string? error = TourValidator.ValidateDateRange(fromDate, toDate);
                    if (error == null)
                        break;
                    OutputHelper.Error(error);
                }

                int order = InputHelper.ReadInt("Qiymətə görə sıralama (1 - artan, 2 - azalan): ",
                    value => value == 1 || value == 2 ? null : "1 və ya 2 daxil edin");

                if (string.IsNullOrWhiteSpace(destination))
                    destination = null;

                var tours = _tourService.Filter(destination, minPrice, maxPrice, fromDate, toDate, order == 1);
                TableHelper.PrintTours(tours);
            }
            catch (Exception ex)
            {
                ErrorHandler.Show(ex);
            }
        }

        public void ShowAvailableSeats()
        {
            try
            {
                OutputHelper.Title("Turun boş yerləri");

                var tour = AskTour();
                int available = _tourService.GetAvailableSeats(tour.Id);

                Console.WriteLine($"Tur: {tour.Name}");
                Console.WriteLine($"Tutum: {tour.Capacity}");
                Console.WriteLine($"Boş yer: {available}");
            }
            catch (Exception ex)
            {
                ErrorHandler.Show(ex);
            }
        }

        public void ShowMostBooked()
        {
            try
            {
                OutputHelper.Title("Ən çox rezerv olunan turlar");

                int topCount = InputHelper.ReadInt("Neçə tur göstərilsin: ", TourValidator.ValidateTopCount);

                var items = _tourService.GetMostBooked(topCount);
                TableHelper.PrintMostBooked(items);
            }
            catch (Exception ex)
            {
                ErrorHandler.Show(ex);
            }
        }

        public void Create()
        {
            try
            {
                OutputHelper.Title("Yeni tur");

                string name = InputHelper.ReadString("Ad: ", TourValidator.ValidateName);
                string destination = InputHelper.ReadString("Təyinat yeri: ", TourValidator.ValidateDestination);
                DateTime startDate = InputHelper.ReadDate("Başlama tarixi (gg.aa.iiii): ", TourValidator.ValidateStartDate);
                decimal price = InputHelper.ReadDecimal("Qiymət (AZN): ", TourValidator.ValidatePrice);
                int capacity = InputHelper.ReadInt("Tutum (yer sayı): ", TourValidator.ValidateCapacity);

                var tour = _tourService.Create(name, destination, startDate, price, capacity);

                OutputHelper.Success($"Tur yaradıldı. Id: {tour.Id}");
            }
            catch (Exception ex)
            {
                ErrorHandler.Show(ex);
            }
        }

        public void Update()
        {
            try
            {
                OutputHelper.Title("Turu yenilə");

                var tour = AskTour();
                int id = tour.Id;

                TableHelper.PrintTours(new[] { tour });
                Console.WriteLine("Dəyişmək istəmədiyiniz sahədə Enter basın.");

                string name = InputHelper.ReadStringOrKeep("Ad", tour.Name, TourValidator.ValidateName);
                string destination = InputHelper.ReadStringOrKeep("Təyinat yeri", tour.Destination, TourValidator.ValidateDestination);
                DateTime startDate = InputHelper.ReadDateOrKeep("Başlama tarixi", tour.StartDate, TourValidator.ValidateStartDate);
                decimal price = InputHelper.ReadDecimalOrKeep("Qiymət", tour.Price, TourValidator.ValidatePrice);
                int capacity = InputHelper.ReadIntOrKeep("Tutum", tour.Capacity, TourValidator.ValidateCapacity);

                bool changed = _tourService.Update(id, name, destination, startDate, price, capacity);

                if (changed)
                    OutputHelper.Success("Tur yeniləndi");
                else
                    OutputHelper.Info("Heç bir dəyişiklik edilmədi");
            }
            catch (Exception ex)
            {
                ErrorHandler.Show(ex);
            }
        }

        public void Delete()
        {
            try
            {
                OutputHelper.Title("Turu sil");

                var tour = AskTour();
                int id = tour.Id;

                TableHelper.PrintTours(new[] { tour });

                int activeCount = _tourService.GetActiveBookingCount(id);
                if (activeCount > 0)
                    OutputHelper.Warning($"Diqqət: bu turun {activeCount} aktiv rezervasiyası var. Tur silinsə, onlar da silinəcək.");

                if (!InputHelper.Confirm("Turu silmək istəyirsiniz?"))
                {
                    OutputHelper.Info("Silinmə ləğv edildi");
                    return;
                }

                int deletedBookings = _tourService.Delete(id);

                OutputHelper.Success($"Tur silindi. Birlikdə silinən rezervasiya sayı: {deletedBookings}");
            }
            catch (Exception ex)
            {
                ErrorHandler.Show(ex);
            }
        }

        // Tur tapılana qədər Id soruşur. İstifadəçi x yazsa, CancelledException atılır.
        private TourEntity AskTour()
        {
            while (true)
            {
                int id = InputHelper.ReadInt("Tur Id: ");

                try
                {
                    return _tourService.GetById(id);
                }
                catch (NotFoundException ex)
                {
                    OutputHelper.Error(ex.Message);
                    OutputHelper.Info("Yenidən cəhd edin və ya ləğv etmək üçün x yazın");
                }
            }
        }
    }
}
