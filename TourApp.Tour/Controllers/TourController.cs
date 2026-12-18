using TourApp.Service.Interfaces;
using TourApp.Service.Validators;
using TourApp.Tour.Helpers;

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

                int id = InputHelper.ReadInt("Tur Id: ");

                var tour = _tourService.GetById(id);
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

                string destination = InputHelper.ReadString("Təyinat yeri: ");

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

                int id = InputHelper.ReadInt("Tur Id: ");

                var tour = _tourService.GetById(id);
                int available = _tourService.GetAvailableSeats(id);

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
    }
}
