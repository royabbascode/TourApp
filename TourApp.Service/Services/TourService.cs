using TourApp.Domain.Entities;
using TourApp.Domain.Models;
using TourApp.Repository.Interfaces;
using TourApp.Service.Exceptions;
using TourApp.Service.Helpers;
using TourApp.Service.Interfaces;
using TourApp.Service.Validators;

namespace TourApp.Service.Services
{
    public class TourService : ITourService
    {
        private readonly IUnitOfWork _unitOfWork;
        public TourService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public Tour Create(string name, string destination, DateTime startDate, decimal price, int capacity)
        {
            var error = TourValidator.ValidateName(name) ?? 
                        TourValidator.ValidateDestination(destination) ??
                        TourValidator.ValidateStartDate(startDate) ??
                        TourValidator.ValidatePrice(price) ??
                        TourValidator.ValidateCapacity(capacity);

            if(error != null) 
                throw new ValidationException(error);

            name = TextHelper.Normalize(name);
            destination = TextHelper.Normalize(destination);
            startDate = startDate.Date;

            if (_unitOfWork.Tours.ExistsDuplicate(name, destination, startDate, price, capacity))
                throw new BusinessRuleException("Eyni məlumatlarla tur artıq mövcuddur");

            var tour = new Tour
            {
                Name = name,
                Destination = destination,
                StartDate = startDate,
                Price = price,
                Capacity = capacity
            };

            _unitOfWork.Tours.Create(tour);
            _unitOfWork.SaveChanges();

            return tour;
        }

        public List<Tour> GetAll() => _unitOfWork.Tours.GetAll();

        public Tour GetById(int id)
        {
            var tour = _unitOfWork.Tours.GetById(id);
            if (tour == null)
                throw new NotFoundException($"Id={id} olan tur tapılmadı");
            return tour;
        }

        public bool Update(int id, string name, string destination, DateTime startDate, decimal price, int capacity)
        {
            var tour = GetById(id);

            if (tour.StartDate.Date < DateTime.Today)
                throw new BusinessRuleException("Başlama tarixi keçmiş turu yeniləmək olmaz");

            var error = TourValidator.ValidateName(name) ?? 
                        TourValidator.ValidateDestination(destination) ??
                        TourValidator.ValidateStartDate(startDate) ??
                        TourValidator.ValidatePrice(price) ??
                        TourValidator.ValidateCapacity(capacity);

            if (error != null)
                throw new ValidationException(error);

            name = TextHelper.Normalize(name);
            destination = TextHelper.Normalize(destination);
            startDate = startDate.Date;

            if (tour.Name == name && tour.Destination == destination && tour.StartDate == startDate
                && tour.Price == price && tour.Capacity == capacity)
                return false;

            int activeSeats = _unitOfWork.Bookings.GetActiveSeatCount(id);
            if (capacity < activeSeats)
                throw new BusinessRuleException(
                    $"Tutum {activeSeats}-dən az ola bilməz, çünki {activeSeats} yer artıq rezerv olunub");

            if (_unitOfWork.Tours.ExistsDuplicate(name, destination, startDate, price, capacity, id))
                throw new BusinessRuleException("Eyni məlumatlarla tur artıq mövcuddur");

            tour.Name = name;
            tour.Destination = destination;
            tour.StartDate = startDate;
            tour.Price = price;
            tour.Capacity = capacity;

            _unitOfWork.Tours.Update(tour);
            _unitOfWork.SaveChanges();

            return true;
        }

        public int GetActiveBookingCount(int tourId)
        {
            GetById(tourId);
            return _unitOfWork.Bookings.GetActiveBookingCount(tourId);
        }

        public int Delete(int id)
        {
            var tour = GetById(id);
            var bookings = _unitOfWork.Bookings.GetTrackedByTour(id);

            foreach (var booking in bookings)
                _unitOfWork.Bookings.Delete(booking);

            _unitOfWork.Tours.Delete(tour);
            _unitOfWork.SaveChanges();

            return bookings.Count;
        }

        public List<Tour> Search(string? keyword)
        {
            keyword = TextHelper.NormalizeForSearch(keyword);

            if (keyword.Length == 0)
                return GetAll();

            return _unitOfWork.Tours.Search(keyword);
        }

        public List<Tour> Filter(string? destination, decimal? minPrice, decimal? maxPrice, DateTime? fromDate, DateTime? toDate, bool ascending)
        {
            var error = TourValidator.ValidatePriceRange(minPrice, maxPrice) ??
                        TourValidator.ValidateDateRange(fromDate, toDate);

            if (error != null)
                throw new ValidationException(error);

            destination = TextHelper.NormalizeForSearch(destination);

            return _unitOfWork.Tours.Filter(destination.Length == 0 ? null : destination,
                minPrice, maxPrice, fromDate?.Date, toDate?.Date, ascending);
        }

        public int GetAvailableSeats(int tourId)
        {
            var tour = GetById(tourId);
            int activeSeats = _unitOfWork.Bookings.GetActiveSeatCount(tourId);

            return tour.Capacity - activeSeats;
        }

        public List<TourSeatSummary> GetMostBooked(int topCount)
        {
            var error = TourValidator.ValidateTopCount(topCount);

            if (error != null)
                throw new ValidationException(error);

            return _unitOfWork.Tours.GetMostBooked(topCount);
        }

        public List<BookableTour> GetBookable() => _unitOfWork.Tours.GetBookable(DateTime.Today);
    }
}
