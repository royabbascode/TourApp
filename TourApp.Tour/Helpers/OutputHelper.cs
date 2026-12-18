namespace TourApp.Tour.Helpers
{
    public static class OutputHelper
    {
        public static void Success(string message) => Write(message, ConsoleColor.Green);
        public static void Error(string message) => Write(message, ConsoleColor.Red);
        public static void Warning(string message) => Write(message, ConsoleColor.Yellow);
        public static void Info(string message) => Write(message, ConsoleColor.Cyan);

        public static void Title(string title)
        {
            Console.WriteLine();
            Write($"=== {title} ===", ConsoleColor.Cyan);
        }

        public static void WaitForEnter()
        {
            Console.Write("\nDavam etmək üçün Enter basın...");
            Console.ReadLine();
        }

        private static void Write(string message, ConsoleColor color)
        {
            var previous = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ForegroundColor = previous;
        }
    }
}
