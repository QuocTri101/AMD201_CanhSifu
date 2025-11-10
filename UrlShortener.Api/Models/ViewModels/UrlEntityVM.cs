using System;

namespace UrlShortener.Api.Models.ViewModels 
{
    //[Bind("Id", "Code", "CreatedAt", "OriginalUrl", "ClickCount")]
    // Removed [Bind] — not needed for response/view models in a JSON API
    public class UrlEntityVM
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        //public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        //Use DateTimeOffset so callers get timezone offset information when serialized
        public DateTimeOffset CreatedAt { get; set; }
        public string OriginalUrl { get; set; } = string.Empty;
        public long ClickCount { get; set; } = 0;
        public object? ShortUrl { get; internal set; }
    }
}