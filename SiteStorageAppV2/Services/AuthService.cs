using System.Linq;
using SiteStorageAppV2.Data;
using SiteStorageAppV2.Models;

namespace SiteStorageAppV2.Services
{
    public class AuthService
    {
        public User Register(string login, string password)
        {
            using (var db = new AppDbContext())
            {
                if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                    return null;

                if (db.Users.Any(x => x.Login == login))
                    return null;

                var user = new User
                {
                    Login = login,
                    Password = password,
                    Role = UserRole.User
                };

                db.Users.Add(user);
                db.SaveChanges();

                return user;
            }
        }

        public User Login(string login, string password)
        {
            using (var db = new AppDbContext())
            {
                return db.Users.FirstOrDefault(x => x.Login == login && x.Password == password);
            }
        }
    }
}