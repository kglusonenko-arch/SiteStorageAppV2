namespace SiteStorageAppV2.Models
{
    public class HttpResult
    {
        public bool IsImage { get; set; }
        public string ContentType { get; set; }
        public string TextContent { get; set; }
        public byte[] ImageBytes { get; set; }
        public string Summary { get; set; }
    }
}