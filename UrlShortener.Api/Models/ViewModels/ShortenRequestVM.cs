namespace UrlShortener.Api.Models.ViewModels;

public class ShortenRequestVM
{
    public string Code { get; set; } = string.Empty;
    public string ShortUrl { get; set; } = string.Empty;
}