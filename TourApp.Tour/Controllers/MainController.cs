using TourApp.Tour.Helpers;
using TourApp.Tour.Session;

namespace TourApp.Tour.Controllers
{
    public class MainController
    {
        private readonly AuthController _authController;
        private readonly TourController _tourController;
        private readonly BookingController _bookingController;
        private readonly CurrentSession _session;

        public MainController(AuthController authController, TourController tourController,
            BookingController bookingController, CurrentSession session)
        {
            _authController = authController;
            _tourController = tourController;
            _bookingController = bookingController;
            _session = session;
        }

        public void Run()
        {
            bool exit = false;

            while (!exit)
            {
                try
                {
                    if (_session.IsLoggedIn)
                        exit = ShowMainMenu();
                    else
                        exit = ShowStartMenu();
                }
                catch (Exception ex)
                {
                    ErrorHandler.Show(ex);
                }
            }

            OutputHelper.Info("Sağ olun!");
        }

        private bool ShowStartMenu()
        {
            OutputHelper.Title("TourApp");
            Console.WriteLine("1. Daxil ol");
            Console.WriteLine("2. Qeydiyyat");
            Console.WriteLine("0. Çıxış");

            int choice = InputHelper.ReadMenuChoice(2);

            if (choice == 1)
                _authController.Login();
            else if (choice == 2)
                _authController.Register();
            else
                return true;

            return false;
        }

        private bool ShowMainMenu()
        {
            OutputHelper.Title($"Əsas menyu ({_session.CurrentUser?.FullName})");
            Console.WriteLine("1. Turlar");
            Console.WriteLine("2. Rezervasiyalar");
            Console.WriteLine("3. Hesabdan çıx");
            Console.WriteLine("0. Proqramdan çıx");

            int choice = InputHelper.ReadMenuChoice(3);

            if (choice == 1)
                ShowTourMenu();
            else if (choice == 2)
                ShowBookingMenu();
            else if (choice == 3)
                _authController.Logout();
            else
                return true;

            return false;
        }

        private void ShowTourMenu()
        {
            bool back = false;

            while (!back)
            {
                OutputHelper.Title("Turlar");
                OutputHelper.Info("Əməliyyat zamanı x yazsanız, əməliyyat ləğv olunur");
                Console.WriteLine("1. Bütün turlar");
                Console.WriteLine("2. Id ilə tur");
                Console.WriteLine("3. Yeni tur");
                Console.WriteLine("4. Turu yenilə");
                Console.WriteLine("5. Turu sil");
                Console.WriteLine("6. Axtarış");
                Console.WriteLine("7. Filtr");
                Console.WriteLine("8. Boş yerlər");
                Console.WriteLine("9. Ən çox rezerv olunanlar");
                Console.WriteLine("0. Geri");

                int choice = InputHelper.ReadMenuChoice(9);

                if (choice == 1)
                    _tourController.ShowAll();
                else if (choice == 2)
                    _tourController.ShowById();
                else if (choice == 3)
                    _tourController.Create();
                else if (choice == 4)
                    _tourController.Update();
                else if (choice == 5)
                    _tourController.Delete();
                else if (choice == 6)
                    _tourController.Search();
                else if (choice == 7)
                    _tourController.Filter();
                else if (choice == 8)
                    _tourController.ShowAvailableSeats();
                else if (choice == 9)
                    _tourController.ShowMostBooked();
                else
                    back = true;
            }
        }

        private void ShowBookingMenu()
        {
            bool back = false;

            while (!back)
            {
                OutputHelper.Title("Rezervasiyalar");
                OutputHelper.Info("Əməliyyat zamanı x yazsanız, əməliyyat ləğv olunur");
                Console.WriteLine("1. Bütün rezervasiyalar");
                Console.WriteLine("2. Id ilə rezervasiya");
                Console.WriteLine("3. Yeni rezervasiya");
                Console.WriteLine("4. Rezervasiyanı yenilə");
                Console.WriteLine("5. Rezervasiyanı ləğv et");
                Console.WriteLine("6. Rezervasiyanı sil");
                Console.WriteLine("7. Turun rezervasiyaları");
                Console.WriteLine("8. Axtarış");
                Console.WriteLine("9. Filtr");
                Console.WriteLine("0. Geri");

                int choice = InputHelper.ReadMenuChoice(9);

                if (choice == 1)
                    _bookingController.ShowAll();
                else if (choice == 2)
                    _bookingController.ShowById();
                else if (choice == 3)
                    _bookingController.Create();
                else if (choice == 4)
                    _bookingController.Update();
                else if (choice == 5)
                    _bookingController.Cancel();
                else if (choice == 6)
                    _bookingController.Delete();
                else if (choice == 7)
                    _bookingController.ShowByTour();
                else if (choice == 8)
                    _bookingController.Search();
                else if (choice == 9)
                    _bookingController.Filter();
                else
                    back = true;
            }
        }
    }
}
