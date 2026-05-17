using System.Linq;
using SiteStorageAppV2.Data;
using SiteStorageAppV2.Models;

namespace SiteStorageAppV2.Services
{
    public static class DbInitializer
    {
        public static void Initialize()
        {
            using (var db = new AppDbContext())
            {
                db.Database.EnsureCreated();

                if (!db.Users.Any())
                {
                    db.Users.Add(new User { Login = "admin", Password = "admin", Role = UserRole.Admin });
                    db.Users.Add(new User { Login = "user", Password = "user", Role = UserRole.User });
                    db.SaveChanges();
                }

                if (!db.Sites.Any())
                {
                    db.Sites.Add(new SiteItem
                    {
                        Name = "JSON Placeholder",
                        Url = "https://jsonplaceholder.typicode.com",
                        ApiPath = "/posts/1",
                        Description = "Тестовый JSON API"
                    });

                    db.Sites.Add(new SiteItem
                    {
                        Name = "GitHub API",
                        Url = "https://api.github.com",
                        ApiPath = "/users/octocat",
                        Description = "Профиль пользователя GitHub"
                    });

                    db.Sites.Add(new SiteItem
                    {
                        Name = "HTTPBin Image PNG",
                        Url = "https://httpbin.org",
                        ApiPath = "/image/png",
                        Description = "Пример ответа в виде картинки"
                    });

                    db.SaveChanges();
                }
            }
        }
    }
}