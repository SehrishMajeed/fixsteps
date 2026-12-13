using System.Data.SqlClient;
using FixSteps.Helpers;
using FixSteps.Models;

namespace FixSteps.DAL
{
    public sealed class AuthRepository
    {
        public UserSession Login(string username, string password)
        {
            using (var connection = DbHelper.Open())
            using (var command = new SqlCommand("SELECT UserID,FullName,Role,PasswordHash FROM Users WHERE Username=@username AND IsActive=1",connection))
            {
                command.Parameters.AddWithValue("@username",username);
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read() || !Passwords.Verify(password,reader.GetString(3))) return null;
                    return new UserSession { UserID=reader.GetInt32(0),FullName=reader.GetString(1),Role=reader.GetString(2) };
                }
            }
        }
    }
}
