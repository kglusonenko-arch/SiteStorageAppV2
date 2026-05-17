using System;

namespace SiteStorageAppV2.Models
{
    public class UserLog
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Action { get; set; }
        public DateTime CreatedAt { get; set; }

        public User User { get; set; }
    }
}