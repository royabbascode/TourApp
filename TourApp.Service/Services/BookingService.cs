using TourApp.Domain.Entities;
using TourApp.Domain.Enums;
using TourApp.Repository.Interfaces;
using TourApp.Service.Exceptions;
using TourApp.Service.Helpers;
using TourApp.Service.Interfaces;
using TourApp.Service.Validators;

namespace TourApp.Service.Services
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BookingService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public Booking Create(int tourId, int userId, string customerName, int seatCount)
        {
            var user = _unitOfWork.Users.GetById(userId);
            if (user == null)
                throw new NotFoundException("İstifadəçi tapılmadı");

            var tour = _unitOfWork.Tours.GetById(tourId);
            if (tour == null)
                throw new NotFoundException($"Id={tourId} olan tur tapılmadı");

            var dateError = BookingValidator.ValidateTourDate(tour.StartDate);
            if (dateError != null)
                throw new BusinessRuleException(dateError);

            var error = BookingValidator.ValidateCustomerName(customerName)
                     ?? BookingValidator.ValidateSeatCount(seatCount);
            if (error != null)
                throw new ValidationException(error);

            customerName = TextHelper.Normalize(customerName);

            if (_unitOfWork.Bookings.ExistsActive(userId, tourId, customerName))
                throw new BusinessRuleException(
                    "Bu ad ilə bu tura artıq rezervasiyanız var. " +
                    "Yer sayını artırmaq üçün mövcud rezervasiyanı yeniləyin");

            int availableSeats = tour.Capacity - _unitOfWork.Bookings.GetActiveSeatCount(tourId);

            if (availableSeats <= 0)
                throw new BusinessRuleException("Bu turda boş yer qalmayıb");

            if (seatCount > availableSeats)
                throw new BusinessRuleException(
                    $"Kifayət qədər boş yer yoxdur. İstənilən: {seatCount}, boş yer: {availableSeats}");

            var booking = new Booking
            {
                TourId = tourId,
                UserId = userId,
                CustomerName = customerName,
                SeatCount = seatCount,
                Status = BookingStatus.Active,
                SeatLines = new List<BookingSeatLine>
                {
                    new BookingSeatLine { SeatCount = seatCount, PricePerSeat = tour.Price}
                }
            };

            _unitOfWork.Bookings.Create(booking);
            _unitOfWork.SaveChanges();

            return booking;
        }

        public List<Booking> GetAll() => _unitOfWork.Bookings.GetAll();

        public Booking GetById(int id)
        {
            var booking = _unitOfWork.Bookings.GetById(id);
            if (booking == null)
                throw new NotFoundException($"Id={id} olan rezervasiya tapılmadı");
            return booking;
        }

        public bool CancelBooking(int bookingId, int currentUserId)
        {
            var booking = GetById(bookingId);

            if (booking.UserId != currentUserId)
                throw new BusinessRuleException("Bu rezervasiya sizə aid deyil");

            if (booking.Status == BookingStatus.Cancelled)
                return false;

            var dateError = BookingValidator.ValidateTourDate(booking.Tour.StartDate);
            if (dateError != null)
                throw new BusinessRuleException("Tur artıq keçib, rezervasiyanı ləğv etmək olmaz");

            booking.Status = BookingStatus.Cancelled;
            _unitOfWork.Bookings.Update(booking);
            _unitOfWork.SaveChanges();

            return true;
        }

        public void Delete(int bookingId, int currentUserId)
        {
            var booking = GetById(bookingId);

            if (booking.UserId != currentUserId)
                throw new BusinessRuleException("Bu rezervasiya sizə aid deyil");

            _unitOfWork.Bookings.Delete(booking);
            _unitOfWork.SaveChanges();
        }

        public List<Booking> GetBookingsByTour(int tourId)
        {
            var tour = _unitOfWork.Tours.GetById(tourId);
            if (tour == null)
                throw new NotFoundException($"Id={tourId} olan tur tapılmadı");

            return _unitOfWork.Bookings.GetByTour(tourId);
        }

        public List<Booking> SearchBookings(string? customerName)
        {
            customerName = TextHelper.NormalizeForSearch(customerName);

            return _unitOfWork.Bookings.SearchByCustomerName(customerName);
        }

        public List<Booking> FilterBookings(BookingStatus? status, DateTime? fromDate, DateTime? toDate, bool ascending)
        {
            var error = BookingValidator.ValidateStatus(status)
                     ?? BookingValidator.ValidateDateRange(fromDate, toDate);

            if (error != null)
                throw new ValidationException(error);

            return _unitOfWork.Bookings.Filter(status, fromDate?.Date, toDate?.Date, ascending);
        }

        public List<Booking> GetMyBookings(int userId, BookingStatus? status = null)
        {
            var statusError = BookingValidator.ValidateStatus(status);
            if (statusError != null)
                throw new ValidationException(statusError);

            if (_unitOfWork.Users.GetById(userId) == null)
                throw new NotFoundException("İstifadəçi tapılmadı");

            return _unitOfWork.Bookings.GetByUser(userId, status);
        }

        public bool Update(int bookingId, int currentUserId, string customerName, int seatCount)
        {
            var booking = GetById(bookingId);

            if (booking.UserId != currentUserId)
                throw new BusinessRuleException("Bu rezervasiya sizə aid deyil");

            if (booking.Status == BookingStatus.Cancelled)
                throw new BusinessRuleException("Ləğv edilmiş rezervasiyanı yeniləmək olmaz");

            if (BookingValidator.ValidateTourDate(booking.Tour.StartDate) != null)
                throw new BusinessRuleException("Tur artıq keçib, rezervasiyanı yeniləmək olmaz");

            var error = BookingValidator.ValidateCustomerName(customerName)
                     ?? BookingValidator.ValidateSeatCount(seatCount);
            if (error != null)
                throw new ValidationException(error);

            customerName = TextHelper.Normalize(customerName);

            if (booking.CustomerName == customerName && booking.SeatCount == seatCount)
                return false;

            if (_unitOfWork.Bookings.ExistsActive(booking.UserId, booking.TourId, customerName, bookingId))
                throw new BusinessRuleException("Bu ad ilə bu tura artıq başqa rezervasiyanız var");

            int availableSeats = booking.Tour.Capacity
                - _unitOfWork.Bookings.GetActiveSeatCount(booking.TourId, bookingId);

            if (seatCount > availableSeats)
                throw new BusinessRuleException(
                    $"Kifayət qədər boş yer yoxdur. İstənilən: {seatCount}, bu rezervasiya üçün maksimum: {availableSeats}");

            int delta = seatCount - booking.SeatCount;

            if (delta > 0)
                AddSeats(booking, delta);
            else if (delta < 0)
                RemoveSeats(booking, -delta);

            booking.CustomerName = customerName;
            booking.SeatCount = seatCount;

            _unitOfWork.SaveChanges();

            return true;
        }

        private static void AddSeats(Booking booking, int count)
        {
            decimal currentPrice = booking.Tour.Price;
            var lastLine = booking.SeatLines.OrderByDescending(l => l.Id).FirstOrDefault();

            if (lastLine != null && lastLine.PricePerSeat == currentPrice)
                lastLine.SeatCount += count;
            else
                booking.SeatLines.Add(new BookingSeatLine { SeatCount = count, PricePerSeat = currentPrice });
        }

        private static void RemoveSeats(Booking booking, int count)
        {
            int toRemove = count;

            foreach (var line in booking.SeatLines.OrderByDescending(l => l.Id).ToList())
            {
                if (toRemove == 0)
                    break;

                if (line.SeatCount <= toRemove)
                {
                    toRemove -= line.SeatCount;
                    booking.SeatLines.Remove(line);
                }
                else
                {
                    line.SeatCount -= toRemove;
                    toRemove = 0;
                }
            }
        }
    }
}
