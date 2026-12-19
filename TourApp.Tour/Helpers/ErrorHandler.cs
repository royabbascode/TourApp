using TourApp.Service.Exceptions;

namespace TourApp.Tour.Helpers
{
    public static class ErrorHandler
    {
        public static bool Show(Exception ex)
        {
            if (ex is CancelledException)
            {
                OutputHelper.Info("Əməliyyat ləğv edildi");
                return false;
            }

            if (ex is AppException)
            {
                OutputHelper.Error(ex.Message);
                OutputHelper.Info("Yenidən cəhd edin və ya ləğv etmək üçün x yazın");
                return true;
            }

            OutputHelper.Error("Gözlənilməz xəta baş verdi. Zəhmət olmasa yenidən cəhd edin.");
            WriteLog(ex);
            return false;
        }

        private static void WriteLog(Exception ex)
        {
            try
            {
                string text = DateTime.Now + Environment.NewLine + ex + Environment.NewLine + Environment.NewLine;
                File.AppendAllText("error.log", text);
            }
            catch
            {
            }
        }
    }
}
