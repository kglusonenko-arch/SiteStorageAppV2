using System;
using SiteStorageAppV2.Data;
using SiteStorageAppV2.Models;

namespace SiteStorageAppV2.Services
{
    public class LogService
    {
        public void AddLog(int userId, string action)
        {
            using (var db = new AppDbContext())
            {
                db.UserLogs.Add(new UserLog
                {
                    UserId = userId,
                    Action = action,
                    CreatedAt = DateTime.Now
                });

                db.SaveChanges();
            }
        }
    }
}