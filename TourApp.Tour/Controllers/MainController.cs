using TourApp.Tour.Helpers;
using TourApp.Tour.Session;

namespace TourApp.Tour.Controllers
{
    public class MainController
    {
        private readonly AuthController _authController;
        private readonly CurrentSession _session;

        public MainController(AuthController authController, CurrentSession session)
        {
            _authController = authController;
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
                OutputHelper.Info("Tur bölməsi tezliklə əlavə olunacaq");
            else if (choice == 2)
                OutputHelper.Info("Rezervasiya bölməsi tezliklə əlavə olunacaq");
            else if (choice == 3)
                _authController.Logout();
            else
                return true;

            return false;
        }
    }
}
