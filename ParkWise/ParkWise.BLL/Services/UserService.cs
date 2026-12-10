using System;
using System.Data;
using System.Text.RegularExpressions;
using ParkWise.DAL;
using ParkWise.DAL.Models;

namespace ParkWise.BLL
{
    public class UserService
    {
        private const int CustomerRoleId = 2;
        private static readonly Regex EmailRegex =
            new Regex(@"^[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}$", RegexOptions.Compiled);
        private static readonly Regex PhoneRegex = new Regex(@"^[0-9+\- ]{7,15}$", RegexOptions.Compiled);

        private readonly UserRepository repo = new UserRepository();

        public ServiceResult Register(string fullName, string email, string phone, string password)
        {
            fullName = (fullName ?? "").Trim();
            email = (email ?? "").Trim().ToLowerInvariant();
            phone = (phone ?? "").Trim();

            if (fullName.Length < 2 || fullName.Length > 100) return ServiceResult.Fail("Enter your full name (2-100 characters).");
            if (email.Length > 150 || !EmailRegex.IsMatch(email)) return ServiceResult.Fail("Enter a valid email address.");
            if (phone.Length > 0 && !PhoneRegex.IsMatch(phone)) return ServiceResult.Fail("Enter a valid phone number.");
            string pwError = ValidatePassword(password);
            if (pwError != null) return ServiceResult.Fail(pwError);

            if (repo.EmailExists(email)) return ServiceResult.Fail("An account with this email already exists.");

            int id = repo.CreateUser(CustomerRoleId, fullName, email, PasswordHasher.Hash(password), phone);
            return ServiceResult.Ok("Registration successful.", null, id);
        }

        public static string ValidatePassword(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8)
                return "Password must be at least 8 characters.";
            bool hasLetter = false, hasDigit = false;
            foreach (char c in password)
            {
                if (char.IsLetter(c)) hasLetter = true;
                if (char.IsDigit(c)) hasDigit = true;
            }
            return hasLetter && hasDigit ? null : "Password must contain at least one letter and one digit.";
        }

        /// <summary>Returns the user when credentials are valid and the account is active; otherwise null.</summary>
        public UserInfo Authenticate(string email, string password)
        {
            email = (email ?? "").Trim().ToLowerInvariant();
            UserInfo user = repo.GetByEmail(email);
            if (user == null || !user.IsActive) return null;
            return PasswordHasher.Verify(password, user.PasswordHash) ? user : null;
        }

        public DataTable GetCustomers() { return repo.GetCustomers(); }

        public void SetActive(int userId, bool isActive) { repo.SetActive(userId, isActive); }
    }
}
