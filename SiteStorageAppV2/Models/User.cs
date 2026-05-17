using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SiteStorageAppV2.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Login { get; set; }

        [Required]
        public string Password { get; set; }

        public UserRole Role { get; set; }

        public ICollection<UserLog> Logs { get; set; }
        public ICollection<FavoriteSite> Favorites { get; set; }
    }
}