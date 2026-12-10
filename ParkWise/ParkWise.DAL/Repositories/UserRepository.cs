using System.Data;
using System.Data.SqlClient;
using ParkWise.DAL.Models;

namespace ParkWise.DAL
{
    public class UserRepository
    {
        private readonly DbConnectionFactory factory = new DbConnectionFactory();

        public UserInfo GetByEmail(string email)
        {
            const string sql =
                "SELECT u.UserId, u.RoleId, r.RoleName, u.FullName, u.Email, u.PasswordHash, u.Phone, u.IsActive " +
                "FROM Users u INNER JOIN Roles r ON r.RoleId = u.RoleId WHERE u.Email = @Email";

            using (SqlConnection con = factory.CreateConnection())
            using (SqlCommand cmd = DbHelper.Cmd(con, sql).With("@Email", SqlDbType.VarChar, email))
            {
                con.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return null;
                    return new UserInfo
                    {
                        UserId = rd.GetInt32(0),
                        RoleId = rd.GetInt32(1),
                        RoleName = rd.GetString(2),
                        FullName = rd.GetString(3),
                        Email = rd.GetString(4),
                        PasswordHash = rd.GetString(5),
                        Phone = rd.IsDBNull(6) ? null : rd.GetString(6),
                        IsActive = rd.GetBoolean(7)
                    };
                }
            }
        }

        public bool EmailExists(string email)
        {
            object count = DbHelper.Scalar(factory, "SELECT COUNT(1) FROM Users WHERE Email = @Email",
                c => c.With("@Email", SqlDbType.VarChar, email));
            return (int)count > 0;
        }

        public int CreateUser(int roleId, string fullName, string email, string passwordHash, string phone)
        {
            const string sql =
                "INSERT INTO Users (RoleId, FullName, Email, PasswordHash, Phone) " +
                "OUTPUT INSERTED.UserId VALUES (@RoleId, @FullName, @Email, @Hash, @Phone)";
            object id = DbHelper.Scalar(factory, sql, c =>
            {
                c.With("@RoleId", SqlDbType.Int, roleId);
                c.With("@FullName", SqlDbType.NVarChar, fullName);
                c.With("@Email", SqlDbType.VarChar, email);
                c.With("@Hash", SqlDbType.NVarChar, passwordHash);
                c.With("@Phone", SqlDbType.VarChar, string.IsNullOrWhiteSpace(phone) ? null : phone);
            });
            return (int)id;
        }

        public DataTable GetCustomers()
        {
            return DbHelper.Query(factory,
                "SELECT UserId, FullName, Email, Phone, IsActive, CreatedAt FROM Users WHERE RoleId = 2 ORDER BY CreatedAt DESC");
        }

        public void SetActive(int userId, bool isActive)
        {
            DbHelper.NonQuery(factory, "UPDATE Users SET IsActive = @A WHERE UserId = @Id AND RoleId = 2", c =>
            {
                c.With("@A", SqlDbType.Bit, isActive);
                c.With("@Id", SqlDbType.Int, userId);
            });
        }
        public void CreateResetToken(int userId, string tokenHash, int lifetimeMinutes)
        {
            // Only the newest reset link stays valid.
            DbHelper.NonQuery(factory,
                "UPDATE PasswordResetTokens SET UsedAt = SYSDATETIME() WHERE UserId = @U AND UsedAt IS NULL",
                c => c.With("@U", SqlDbType.Int, userId));

            DbHelper.NonQuery(factory,
                "INSERT INTO PasswordResetTokens (UserId, TokenHash, ExpiresAt) " +
                "VALUES (@U, @H, DATEADD(MINUTE, @M, SYSDATETIME()))",
                c =>
                {
                    c.With("@U", SqlDbType.Int, userId);
                    c.With("@H", SqlDbType.Char, tokenHash);
                    c.With("@M", SqlDbType.Int, lifetimeMinutes);
                });
        }



        /// <summary>Uses the token (once, before it expires) and sets the new password in one transaction.</summary>
        public bool ResetPasswordWithToken(string tokenHash, string newPasswordHash)
        {
            using (SqlConnection con = factory.CreateConnection())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    int userId;
                    using (SqlCommand cmd = DbHelper.Cmd(con,
                        "UPDATE PasswordResetTokens SET UsedAt = SYSDATETIME() OUTPUT INSERTED.UserId " +
                        "WHERE TokenHash = @H AND UsedAt IS NULL AND ExpiresAt > SYSDATETIME()", tx)
                        .With("@H", SqlDbType.Char, tokenHash))
                    {
                        object result = cmd.ExecuteScalar();
                        if (result == null) return false;
                        userId = (int)result;
                    }

                    using (SqlCommand cmd = DbHelper.Cmd(con,
                        "UPDATE Users SET PasswordHash = @P WHERE UserId = @U AND IsActive = 1", tx)
                        .With("@P", SqlDbType.NVarChar, newPasswordHash)
                        .With("@U", SqlDbType.Int, userId))
                    {
                        if (cmd.ExecuteNonQuery() != 1) return false;
                    }

                    tx.Commit();
                    return true;
                }
            }
        }
    }
}