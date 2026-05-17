namespace SiteStorageAppV2.Models
{
    public class FavoriteSite
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int SiteItemId { get; set; }

        public User User { get; set; }
        public SiteItem SiteItem { get; set; }
    }
}