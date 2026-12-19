using TourApp.Service.Exceptions;

namespace TourApp.Tour.Helpers
{
    public static class ErrorHandler
    {
        public static void Show(Exception ex)
        {
            if (ex is CancelledException)
            {
                OutputHelper.Info("Əməliyyat ləğv edildi");
                return;
            }

            if (ex is AppException)
            {
                OutputHelper.Error(ex.Message);
                return;
            }

            OutputHelper.Error("Gözlənilməz xəta baş verdi. Zəhmət olmasa yenidən cəhd edin.");
            WriteLog(ex);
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
