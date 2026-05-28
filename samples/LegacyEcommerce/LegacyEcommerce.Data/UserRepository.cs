using System;
using System.Data;
using System.Data.SqlClient;
using LegacyEcommerce.Models;
using LegacyEcommerce.Utilities;

namespace LegacyEcommerce.Data
{
    public class UserRepository : IUserRepository
    {
        public User Login(string username, string password)
        {
            // LEGACY PATTERN: Password hashing is orchestrated directly in the repository.
            var hashedPassword = StringHelper.HashPassword(password);
            var dataTable = DatabaseHelper.ExecuteStoredProcedure(
                "sp_LoginUser",
                new SqlParameter("@Username", username),
                new SqlParameter("@PasswordHash", hashedPassword));

            if (dataTable.Rows.Count == 0)
            {
                return null;
            }

            return this.MapUser(dataTable.Rows[0]);
        }

        public int Register(string username, string password, string email, string firstName, string lastName)
        {
            // LEGACY PATTERN: Registration workflow stays entirely synchronous.
            var hashedPassword = StringHelper.HashPassword(password);

            using (var connection = DatabaseHelper.GetConnection())
            using (var command = new SqlCommand("sp_RegisterUser", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@PasswordHash", hashedPassword);
                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@FirstName", firstName);
                command.Parameters.AddWithValue("@LastName", lastName);

                connection.Open();
                var result = command.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                {
                    return -1;
                }

                return Convert.ToInt32(result);
            }
        }

        public User GetUserById(int userId)
        {
            var dataTable = DatabaseHelper.ExecuteStoredProcedureWithParams(
                "SELECT * FROM Users WHERE UserId = @UserId",
                new SqlParameter("@UserId", userId));

            if (dataTable.Rows.Count == 0)
            {
                return null;
            }

            return this.MapUser(dataTable.Rows[0]);
        }

        private User MapUser(DataRow row)
        {
            // LEGACY PATTERN: Manual entity mapping in repository code.
            var user = new User();
            user.UserId = row["UserId"] == DBNull.Value ? 0 : Convert.ToInt32(row["UserId"]);
            user.Username = row["Username"] == DBNull.Value ? string.Empty : row["Username"].ToString();
            user.Email = row["Email"] == DBNull.Value ? string.Empty : row["Email"].ToString();
            user.FirstName = row["FirstName"] == DBNull.Value ? string.Empty : row["FirstName"].ToString();
            user.LastName = row["LastName"] == DBNull.Value ? string.Empty : row["LastName"].ToString();
            user.Role = row.Table.Columns.Contains("Role") && row["Role"] != DBNull.Value ? row["Role"].ToString() : string.Empty;
            user.IsActive = row.Table.Columns.Contains("IsActive") && row["IsActive"] != DBNull.Value && Convert.ToBoolean(row["IsActive"]);
            user.CreatedDate = row.Table.Columns.Contains("CreatedDate") && row["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(row["CreatedDate"]) : DateTime.MinValue;
            user.LastLoginDate = row.Table.Columns.Contains("LastLoginDate") && row["LastLoginDate"] != DBNull.Value ? Convert.ToDateTime(row["LastLoginDate"]) : DateTime.MinValue;
            return user;
        }
    }
}
