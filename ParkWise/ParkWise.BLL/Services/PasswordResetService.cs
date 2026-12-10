using System;
using System.Configuration;
using System.IO;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using ParkWise.DAL;
using ParkWise.DAL.Models;

namespace ParkWise.BLL
{
    public class PasswordResetService
    {
        private const int TokenLifetimeMinutes = 30;
        private readonly UserRepository repo = new UserRepository();

        /// <summary>
        /// Always behaves the same from the outside, so nobody can use this to discover which emails are registered.
        /// </summary>
        public void RequestReset(string email, string resetPageUrl, string logFolder)
        {
            email = (email ?? "").Trim().ToLowerInvariant();
            UserInfo user = repo.GetByEmail(email);
            if (user == null || !user.IsActive) return;

            string token = NewToken();
            repo.CreateResetToken(user.UserId, HashToken(token), TokenLifetimeMinutes);

            string link = resetPageUrl + "?token=" + Uri.EscapeDataString(token);
            Deliver(user, link, logFolder);
        }

        public void RequestReset(object text, string resetUrl, string v)
        {
            throw new NotImplementedException();
        }

        public ServiceResult ResetPassword(string token, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(token)) return ServiceResult.Fail("This reset link is invalid.");

            string pwError = UserService.ValidatePassword(newPassword);
            if (pwError != null) return ServiceResult.Fail(pwError);

            bool ok = repo.ResetPasswordWithToken(HashToken(token.Trim()), PasswordHasher.Hash(newPassword));
            return ok
                ? ServiceResult.Ok("Your password has been changed. You can sign in now.")
                : ServiceResult.Fail("This reset link is invalid or has expired. Please request a new one.");
        }

        // ---------- helpers ----------
        private static string NewToken()
        {
            byte[] bytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes).Replace('+', '-').Replace('/', '_').TrimEnd('=');
        }

        private static string HashToken(string token)
        {
            using (var sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(token));
                var sb = new StringBuilder(64);
                foreach (byte b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private static void Deliver(UserInfo user, string link, string logFolder)
        {
            bool smtpEnabled = string.Equals(ConfigurationManager.AppSettings["SmtpEnabled"], "true",
                                             StringComparison.OrdinalIgnoreCase);
            if (smtpEnabled)
            {
                try
                {
                    using (var msg = new MailMessage())
                    {
                        msg.To.Add(user.Email);
                        msg.Subject = "ParkWise password reset";
                        msg.Body = "Hello " + user.FullName + ",\r\n\r\n" +
                                   "Use this link to choose a new password (valid for " + TokenLifetimeMinutes + " minutes):\r\n" +
                                   link + "\r\n\r\nIf you did not ask for this, ignore this email.";
                        using (var smtp = new SmtpClient()) smtp.Send(msg);   // settings: <system.net><mailSettings> in Web.config
                    }
                }
                catch (Exception ex)
                {
                    ErrorLogger.Log(ex, logFolder);   // never tell the visitor whether sending worked
                }
            }
            else
            {
                // Development mode: write the link to a file instead of emailing it.
                try
                {
                    Directory.CreateDirectory(logFolder);
                    File.AppendAllText(Path.Combine(logFolder, "reset-links.txt"),
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + user.Email + "  " + link + Environment.NewLine);
                }
                catch { /* ignore */ }
            }
        }
    }
}