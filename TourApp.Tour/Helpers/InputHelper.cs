using System.Globalization;
using System.Text;

namespace TourApp.Tour.Helpers
{
    public static class InputHelper
    {
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
        private static readonly string[] DateFormats = { "dd.MM.yyyy", "d.M.yyyy" };

        private delegate bool Parser<T>(string input, out T value);

        private const string IntError = "Tam ədəd daxil edin (məsələn 5)";
        private const string DecimalError = "Rəqəm daxil edin (məsələn 12.5)";
        private const string DateError = "Tarixi gg.aa.iiii formatında daxil edin (məsələn 25.12.2026)";

        
        public static string ReadString(string prompt, Func<string, string?>? validate = null)
        {
            while (true)
            {
                string input = ReadRaw(prompt);
                string? error = validate?.Invoke(input);
                if (error == null)
                    return input;
                OutputHelper.Error(error);
            }
        }

        public static string ReadStringOrKeep(string label, string current, Func<string, string?>? validate = null)
        {
            while (true)
            {
                string input = ReadRaw($"{label} [{current}]: ");
                if (string.IsNullOrWhiteSpace(input))
                    return current;
                string? error = validate?.Invoke(input);
                if (error == null)
                    return input;
                OutputHelper.Error(error);
            }
        }

        public static string ReadPassword(string prompt, Func<string, string?>? validate = null)
        {
            while (true)
            {
                string input = ReadPasswordRaw(prompt);
                string? error = validate?.Invoke(input);
                if (error == null)
                    return input;
                OutputHelper.Error(error);
            }
        }

        
        public static int ReadInt(string prompt, Func<int, string?>? validate = null) => Read(prompt, TryParseInt, IntError, validate);

        public static int ReadIntOrKeep(string label, int current, Func<int, string?>? validate = null) =>
            ReadOrKeep(label, current, current.ToString(Invariant), TryParseInt, IntError, validate);

        public static int ReadMenuChoice(int maxOption) => ReadInt("Seçiminiz: ", v => v < 0 || v > maxOption
                ? $"Yanlış seçim. 0 ilə {maxOption} arasında rəqəm daxil edin" : null);

        
        public static decimal ReadDecimal(string prompt, Func<decimal, string?>? validate = null) =>
            Read(prompt, TryParseDecimal, DecimalError, validate);

        public static decimal ReadDecimalOrKeep(string label, decimal current, Func<decimal, string?>? validate = null) =>
            ReadOrKeep(label, current, current.ToString("0.00", Invariant), TryParseDecimal, DecimalError, validate);

        public static decimal? ReadOptionalDecimal(string prompt, Func<decimal, string?>? validate = null) =>
            ReadOptional(prompt, TryParseDecimal, DecimalError, validate);

        
        public static DateTime ReadDate(string prompt, Func<DateTime, string?>? validate = null) => 
            Read(prompt, TryParseDate, DateError, validate);

        public static DateTime ReadDateOrKeep(string label, DateTime current, Func<DateTime, string?>? validate = null) =>
            ReadOrKeep(label, current, current.ToString("dd.MM.yyyy", Invariant), TryParseDate, DateError, validate);

        public static DateTime? ReadOptionalDate(string prompt, Func<DateTime, string?>? validate = null) =>
            ReadOptional(prompt, TryParseDate, DateError, validate);

        
        public static bool Confirm(string question)
        {
            while (true)
            {
                string input = ReadRaw($"{question} (hə/yox): ").Trim().ToLowerInvariant();

                if (input is "hə" or "he" or "h")
                    return true;
                if (input is "yox" or "xeyr" or "n")
                    return false;

                OutputHelper.Error("Zəhmət olmasa 'hə' və ya 'yox' yazın");
            }
        }

        
        private static T Read<T>(string prompt, Parser<T> parse, string parseError, Func<T, string?>? validate)
        {
            while (true)
            {
                string input = ReadRaw(prompt).Trim();

                if (!parse(input, out T value))
                {
                    OutputHelper.Error(parseError);
                    continue;
                }

                string? error = validate?.Invoke(value);
                if (error == null)
                    return value;
                OutputHelper.Error(error);
            }
        }

        private static T ReadOrKeep<T>(string label, T current, string display,
            Parser<T> parse, string parseError, Func<T, string?>? validate)
        {
            while (true)
            {
                string input = ReadRaw($"{label} [{display}]: ").Trim();

                if (input.Length == 0)
                    return current;

                if (!parse(input, out T value))
                {
                    OutputHelper.Error(parseError);
                    continue;
                }

                string? error = validate?.Invoke(value);
                if (error == null)
                    return value;
                OutputHelper.Error(error);
            }
        }

        private static T? ReadOptional<T>(string prompt, Parser<T> parse, string parseError,
            Func<T, string?>? validate) where T : struct
        {
            while (true)
            {
                string input = ReadRaw(prompt).Trim();

                if (input.Length == 0)
                    return null;

                if (!parse(input, out T value))
                {
                    OutputHelper.Error(parseError);
                    continue;
                }

                string? error = validate?.Invoke(value);
                if (error == null)
                    return value;
                OutputHelper.Error(error);
            }
        }

        
        private static bool TryParseInt(string input, out int value) =>
            int.TryParse(input, NumberStyles.Integer, Invariant, out value);

        private static bool TryParseDecimal(string input, out decimal value) => decimal.TryParse(input.Replace(',', '.'),
            NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, Invariant, out value);

        private static bool TryParseDate(string input, out DateTime value) =>
            DateTime.TryParseExact(input, DateFormats, Invariant, DateTimeStyles.None, out value);

        
        private static string ReadRaw(string prompt)
        {
            Console.Write(prompt);
            string line = ReadLineOrExit();
            CheckCancel(line);
            return line;
        }

        private static void CheckCancel(string input)
        {
            if (input.Trim().ToLowerInvariant() == "x")
                throw new CancelledException();
        }

        private static string ReadLineOrExit()
        {
            string? line = Console.ReadLine();
            if (line == null)
            {
                OutputHelper.Warning("\nGiriş axını bağlandı. Proqram bağlanır.");
                Environment.Exit(0);
            }
            return line;
        }

        private static string ReadPasswordRaw(string prompt)
        {
            Console.Write(prompt);

            if (Console.IsInputRedirected)
            {
                string line = ReadLineOrExit();
                CheckCancel(line);
                return line;
            }

            var password = new StringBuilder();
            while (true)
            {
                var key = Console.ReadKey(intercept: true);

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    CheckCancel(password.ToString());
                    return password.ToString();
                }

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password.Length--;
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    password.Append(key.KeyChar);
                    Console.Write('*');
                }
            }
        }
    }
}
