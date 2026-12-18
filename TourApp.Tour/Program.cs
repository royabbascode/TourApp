using System.Text;
using TourApp.Repository.Data;
using TourApp.Repository.Repositories;
using TourApp.Service.Services;
using TourApp.Tour.Controllers;
using TourApp.Tour.Session;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

using var unitOfWork = new UnitOfWork(new AppDbContext());

var session = new CurrentSession();

var authService = new AuthService(unitOfWork);
var tourService = new TourService(unitOfWork);
var bookingService = new BookingService(unitOfWork);

var authController = new AuthController(authService, session);
var tourController = new TourController(tourService);
var bookingController = new BookingController(bookingService, tourService, session);

var mainController = new MainController(authController, tourController, bookingController, session);

mainController.Run();