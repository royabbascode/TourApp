namespace TourApp.Service.Helpers
{
    public static class TextHelper
    {
        public static string Normalize(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            return string.Join(" ", text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        }

        public static string NormalizeForSearch(string? text)
        {
            return Normalize(text).Replace('İ', 'i');
        }
    }
}
