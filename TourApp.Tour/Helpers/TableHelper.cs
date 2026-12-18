using System.Globalization;
using TourApp.Domain.Entities;
using TourApp.Domain.Enums;
using TourApp.Domain.Models;
using TourEntity = TourApp.Domain.Entities.Tour;

namespace TourApp.Tour.Helpers
{
    public static class TableHelper
    {
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
        private const int MaxColumnWidth = 28;

        
        public static void PrintTours(IEnumerable<TourEntity> tours)
        {
            var rows = tours.Select(t => new[]
            {
                t.Id.ToString(),
                t.Name,
                t.Destination,
                FormatDate(t.StartDate),
                FormatMoney(t.Price),
                t.Capacity.ToString(),
                t.StartDate.Date < DateTime.Today ? "Keçib" : ""
            }).ToList();

            PrintTable(
                new[] { "Id", "Ad", "Təyinat yeri", "Başlama", "Qiymət (AZN)", "Tutum", "" },
                rows,
                new[] { true, false, false, false, true, true, false });
        }

        public static void PrintBookableTours(IEnumerable<BookableTour> tours)
        {
            var rows = tours.Select(t => new[]
            {
                t.Id.ToString(),
                t.Name,
                t.Destination,
                FormatDate(t.StartDate),
                FormatMoney(t.Price),
                t.AvailableSeats.ToString()
            }).ToList();

            PrintTable(
                new[] { "Id", "Ad", "Təyinat yeri", "Başlama", "Qiymət (AZN)", "Boş yer" },
                rows,
                new[] { true, false, false, false, true, true });
        }

        public static void PrintMostBooked(IEnumerable<TourSeatSummary> items)
        {
            int number = 0;
            var rows = items.Select(i => new[]
            {
                (++number).ToString(),
                i.TourName,
                i.TotalSeats.ToString(),
                i.Capacity.ToString(),
                i.OccupancyPercent.ToString("0.#", Invariant) + "%"
            }).ToList();

            PrintTable(
                new[] { "#", "Tur", "Tutulmuş yer", "Tutum", "Doluluq" },
                rows,
                new[] { true, false, true, true, true });
        }

        
        public static void PrintBookings(IEnumerable<Booking> bookings)
        {
            var rows = bookings.Select(b => new[]
            {
                b.Id.ToString(),
                b.Tour?.Name ?? "-",
                b.CustomerName,
                b.SeatCount.ToString(),
                FormatMoney(b.TotalPrice),
                StatusText(b.Status),
                FormatDate(b.CreatedAt)
            }).ToList();

            PrintTable(
                new[] { "Id", "Tur", "Müştəri", "Yer", "Cəmi (AZN)", "Status", "Yaradılıb" },
                rows,
                new[] { true, false, false, true, true, false, false });
        }

        public static void PrintBookingDetails(Booking b)
        {
            Console.WriteLine($"Id:         {b.Id}");

            if (b.Tour != null)
                Console.WriteLine($"Tur:        {b.Tour.Name} ({b.Tour.Destination}, {FormatDate(b.Tour.StartDate)})");

            Console.WriteLine($"Müştəri:    {b.CustomerName}");
            Console.WriteLine($"Status:     {StatusText(b.Status)}");
            Console.WriteLine($"Yer sayı:   {b.SeatCount}");

            var lines = b.SeatLines.OrderBy(l => l.Id).ToList();
            if (lines.Count > 0)
            {
                string breakdown = string.Join(" + ",
                    lines.Select(l => $"{l.SeatCount} × {FormatMoney(l.PricePerSeat)}"));
                Console.WriteLine($"Qiymət:     {breakdown} = {FormatMoney(b.TotalPrice)} AZN");
            }

            Console.WriteLine($"Yaradılıb:  {b.CreatedAt.ToString("dd.MM.yyyy HH:mm", Invariant)}");
        }

        
        public static string StatusText(BookingStatus status) => status switch
        {
            BookingStatus.Active => "Aktiv",
            BookingStatus.Cancelled => "Ləğv edilib",
            _ => status.ToString()
        };

        public static string FormatDate(DateTime date) => date.ToString("dd.MM.yyyy", Invariant);

        public static string FormatMoney(decimal amount) => amount.ToString("0.00", Invariant);

        
        private static void PrintTable(string[] headers, List<string[]> rows, bool[] rightAlign)
        {
            if (rows.Count == 0)
            {
                OutputHelper.Info("Siyahı boşdur");
                return;
            }

            int columns = headers.Length;
            var widths = new int[columns];

            for (int c = 0; c < columns; c++)
            {
                widths[c] = headers[c].Length;
                foreach (var row in rows)
                    widths[c] = Math.Max(widths[c], Math.Min(row[c].Length, MaxColumnWidth));
            }

            WriteRow(headers, widths, rightAlign);
            Console.WriteLine(new string('-', widths.Sum() + 2 * (columns - 1)));

            foreach (var row in rows)
                WriteRow(row, widths, rightAlign);
        }

        private static void WriteRow(string[] cells, int[] widths, bool[] rightAlign)
        {
            var parts = new string[cells.Length];

            for (int c = 0; c < cells.Length; c++)
            {
                string text = Truncate(cells[c], widths[c]);
                parts[c] = rightAlign[c] ? text.PadLeft(widths[c]) : text.PadRight(widths[c]);
            }

            Console.WriteLine(string.Join("  ", parts).TrimEnd());
        }

        private static string Truncate(string text, int width)
        {
            if (text.Length <= width)
                return text;
            if (width <= 3)
                return text[..width];
            return text[..(width - 3)] + "...";
        }
    }
}
