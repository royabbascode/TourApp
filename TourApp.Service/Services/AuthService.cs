using TourApp.Domain.Entities;
using TourApp.Repository.Interfaces;
using TourApp.Service.Exceptions;
using TourApp.Service.Helpers;
using TourApp.Service.Interfaces;
using TourApp.Service.Validators;

namespace TourApp.Service.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuthService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public User Register(string fullName, string email, string password, string confirmPassword)
        {
            var error = AuthValidator.ValidateFullName(fullName)
                     ?? AuthValidator.ValidateEmail(email)
                     ?? AuthValidator.ValidatePassword(password)
                     ?? AuthValidator.ValidateConfirmPassword(password, confirmPassword);

            if (error != null)
                throw new ValidationException(error);

            fullName = TextHelper.Normalize(fullName);
            email = email.Trim().ToLowerInvariant();

            if (_unitOfWork.Users.ExistsByEmail(email))
                throw new BusinessRuleException("Bu e-poçt artıq qeydiyyatdan keçib");

            var user = new User
            {
                FullName = fullName,
                Email = email,
                PasswordHash = PasswordHasher.Hash(password)
            };

            _unitOfWork.Users.Create(user);
            _unitOfWork.SaveChanges();

            return user;
        }

        public User Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ValidationException("E-poçt boş ola bilməz");

            if (string.IsNullOrWhiteSpace(password))
                throw new ValidationException("Şifrə boş ola bilməz");

            var user = _unitOfWork.Users.GetByEmail(email.Trim().ToLowerInvariant());

            if (user == null || !PasswordHasher.Verify(password, user.PasswordHash))
                throw new BusinessRuleException("E-poçt və ya şifrə yanlışdır");

            return user;
        }
    }
}
