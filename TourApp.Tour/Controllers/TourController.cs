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
                if (tours.Count == 0)
                {
                    OutputHelper.Info("Hazırda heç bir tur yoxdur");
                    return;
                }

                TableHelper.PrintTours(tours);
            }
            catch (Exception ex)
            {
                ErrorHandler.Show(ex);
            }
        }

        public void ShowById()
        {
            OutputHelper.Title("Id ilə tur");

            while (true)
            {
                try
                {
                    if (!HasTours())
                        return;

                    int id = InputHelper.ReadInt("Tur Id: ");

                    var tour = _tourService.GetById(id);
                    TableHelper.PrintTours(new[] { tour });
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
                OutputHelper.Title("Tur axtarışı");

                if (!HasTours())
                    return;

                string keyword = InputHelper.ReadString("Axtarış sözü (ad və ya təyinat yeri): ");

                var tours = _tourService.Search(keyword);
                if (tours.Count == 0)
                {
                    OutputHelper.Info("Heç bir tur tapılmadı");
                    return;
                }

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

                if (!HasTours())
                    return;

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
                if (tours.Count == 0)
                {
                    OutputHelper.Info("Bu şərtlərə uyğun tur tapılmadı");
                    return;
                }

                TableHelper.PrintTours(tours);
            }
            catch (Exception ex)
            {
                ErrorHandler.Show(ex);
            }
        }

        public void ShowAvailableSeats()
        {
            OutputHelper.Title("Turun boş yerləri");

            while (true)
            {
                try
                {
                    if (!ShowTourList())
                        return;

                    int id = InputHelper.ReadInt("Tur Id: ");

                    var tour = _tourService.GetById(id);
                    int available = _tourService.GetAvailableSeats(id);

                    Console.WriteLine($"Tur: {tour.Name}");
                    Console.WriteLine($"Tutum: {tour.Capacity}");
                    Console.WriteLine($"Boş yer: {available}");
                    return;
                }
                catch (Exception ex)
                {
                    if (!ErrorHandler.Show(ex))
                        return;
                }
            }
        }

        public void ShowMostBooked()
        {
            OutputHelper.Title("Ən çox rezerv olunan turlar");

            while (true)
            {
                try
                {
                    int tourCount = _tourService.GetAll().Count;
                    if (tourCount == 0)
                    {
                        OutputHelper.Info("Hazırda heç bir tur yoxdur");
                        return;
                    }

                    int topCount = InputHelper.ReadInt("Neçə tur göstərilsin: ",
                        value => TourValidator.ValidateTopCount(value)
                            ?? (value > tourCount ? $"Bazada {tourCount} tur var, ən çox {tourCount} tur seçə bilərsiniz" : null));

                    var items = _tourService.GetMostBooked(topCount);
                    if (items.Count == 0)
                    {
                        OutputHelper.Info("Hələ heç bir turun rezervasiyası yoxdur");
                        return;
                    }

                    TableHelper.PrintMostBooked(items);
                    return;
                }
                catch (Exception ex)
                {
                    if (!ErrorHandler.Show(ex))
                        return;
                }
            }
        }

        public void Create()
        {
            OutputHelper.Title("Yeni tur");

            while (true)
            {
                try
                {
                    string name = InputHelper.ReadString("Ad: ", TourValidator.ValidateName);
                    string destination = InputHelper.ReadString("Təyinat yeri: ", TourValidator.ValidateDestination);
                    DateTime startDate = InputHelper.ReadDate("Başlama tarixi (gg.aa.iiii): ", TourValidator.ValidateStartDate);
                    decimal price = InputHelper.ReadDecimal("Qiymət (AZN): ", TourValidator.ValidatePrice);
                    int capacity = InputHelper.ReadInt("Tutum (yer sayı): ", TourValidator.ValidateCapacity);

                    var tour = _tourService.Create(name, destination, startDate, price, capacity);

                    OutputHelper.Success($"Tur yaradıldı. Id: {tour.Id}");
                    return;
                }
                catch (Exception ex)
                {
                    if (!ErrorHandler.Show(ex))
                        return;
                }
            }
        }

        public void Update()
        {
            OutputHelper.Title("Turu yenilə");

            while (true)
            {
                try
                {
                    if (!ShowTourList())
                        return;

                    int id = InputHelper.ReadInt("Tur Id: ");
                    var tour = _tourService.GetById(id);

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
            OutputHelper.Title("Turu sil");

            while (true)
            {
                try
                {
                    if (!ShowTourList())
                        return;

                    int id = InputHelper.ReadInt("Tur Id: ");
                    var tour = _tourService.GetById(id);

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
                    return;
                }
                catch (Exception ex)
                {
                    if (!ErrorHandler.Show(ex))
                        return;
                }
            }
        }

        private bool ShowTourList()
        {
            var tours = _tourService.GetAll();

            if (tours.Count == 0)
            {
                OutputHelper.Info("Hazırda heç bir tur yoxdur");
                return false;
            }

            TableHelper.PrintTours(tours);
            return true;
        }

        private bool HasTours()
        {
            if (_tourService.GetAll().Count > 0)
                return true;

            OutputHelper.Info("Hazırda heç bir tur yoxdur");
            return false;
        }
    }
}
