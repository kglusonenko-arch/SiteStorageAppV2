using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SiteStorageAppV2.Data;
using SiteStorageAppV2.Models;

namespace SiteStorageAppV2.Services
{
    public class UserDataService
    {
        public List<SiteItem> GetSites()
        {
            using (var db = new AppDbContext())
            {
                return db.Sites.OrderBy(x => x.Name).ToList();
            }
        }

        public List<FavoriteSite> GetFavorites(int userId)
        {
            using (var db = new AppDbContext())
            {
                return db.FavoriteSites
                    .Include(x => x.SiteItem)
                    .Where(x => x.UserId == userId)
                    .OrderBy(x => x.SiteItem.Name)
                    .ToList();
            }
        }

        public List<UserLog> GetLogs(int userId)
        {
            using (var db = new AppDbContext())
            {
                return db.UserLogs
                    .Where(x => x.UserId == userId)
                    .OrderByDescending(x => x.CreatedAt)
                    .ToList();
            }
        }

        public void AddSite(SiteItem item)
        {
            using (var db = new AppDbContext())
            {
                db.Sites.Add(item);
                db.SaveChanges();
            }
        }

        public void DeleteSite(int siteId)
        {
            using (var db = new AppDbContext())
            {
                var entity = db.Sites.FirstOrDefault(x => x.Id == siteId);
                if (entity != null)
                {
                    db.Sites.Remove(entity);
                    db.SaveChanges();
                }
            }
        }

        public void AddFavorite(int userId, int siteId)
        {
            using (var db = new AppDbContext())
            {
                var exists = db.FavoriteSites.Any(x => x.UserId == userId && x.SiteItemId == siteId);
                if (!exists)
                {
                    db.FavoriteSites.Add(new FavoriteSite
                    {
                        UserId = userId,
                        SiteItemId = siteId
                    });

                    db.SaveChanges();
                }
            }
        }

        public void RemoveFavorite(int favoriteId)
        {
            using (var db = new AppDbContext())
            {
                var entity = db.FavoriteSites.FirstOrDefault(x => x.Id == favoriteId);
                if (entity != null)
                {
                    db.FavoriteSites.Remove(entity);
                    db.SaveChanges();
                }
            }
        }
    }
}