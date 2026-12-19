using TourApp.Service.Interfaces;
using TourApp.Service.Validators;
using TourApp.Tour.Helpers;
using TourApp.Tour.Session;

namespace TourApp.Tour.Controllers
{
    public class AuthController
    {
        private readonly IAuthService _authService;
        private readonly CurrentSession _session;

        public AuthController(IAuthService authService, CurrentSession session)
        {
            _authService = authService;
            _session = session;
        }

        public void Register()
        {
            OutputHelper.Title("Qeydiyyat");
            OutputHelper.Info("Əməliyyat zamanı x yazsanız, əməliyyat ləğv olunur");

            while (true)
            {
                try
                {
                    string fullName = InputHelper.ReadString("Ad və soyad: ", AuthValidator.ValidateFullName);
                    string email = InputHelper.ReadString("E-poçt: ", AuthValidator.ValidateEmail);
                    string password = InputHelper.ReadPassword("Şifrə: ", AuthValidator.ValidatePassword);
                    string confirmPassword = InputHelper.ReadPassword("Şifrənin təsdiqi: ",
                        confirm => AuthValidator.ValidateConfirmPassword(password, confirm));

                    var user = _authService.Register(fullName, email, password, confirmPassword);

                    _session.Login(user);
                    OutputHelper.Success($"Qeydiyyat uğurludur. Xoş gəldiniz, {user.FullName}!");
                    return;
                }
                catch (Exception ex)
                {
                    if (!ErrorHandler.Show(ex))
                        return;
                }
            }
        }

        public void Login()
        {
            OutputHelper.Title("Daxil ol");
            OutputHelper.Info("Əməliyyat zamanı x yazsanız, əməliyyat ləğv olunur");

            while (true)
            {
                try
                {
                    string email = InputHelper.ReadString("E-poçt: ",
                        value => string.IsNullOrWhiteSpace(value) ? "E-poçt boş ola bilməz" : null);
                    string password = InputHelper.ReadPassword("Şifrə: ",
                        value => string.IsNullOrWhiteSpace(value) ? "Şifrə boş ola bilməz" : null);

                    var user = _authService.Login(email, password);

                    _session.Login(user);
                    OutputHelper.Success($"Xoş gəldiniz, {user.FullName}!");
                    return;
                }
                catch (Exception ex)
                {
                    if (!ErrorHandler.Show(ex))
                        return;
                }
            }
        }

        public void Logout()
        {
            _session.Logout();
            OutputHelper.Info("Hesabdan çıxdınız");
        }
    }
}
