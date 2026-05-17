using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SiteStorageAppV2.Models
{
    public class SiteItem
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Url { get; set; }

        public string ApiPath { get; set; }
        public string Description { get; set; }

        public ICollection<FavoriteSite> FavoritedBy { get; set; }
    }
}