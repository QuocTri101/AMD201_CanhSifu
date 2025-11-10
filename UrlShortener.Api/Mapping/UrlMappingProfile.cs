using AutoMapper;
using UrlShortener.Api.Models;
using UrlShortener.Api.Models.ViewModels;
using System;

namespace UrlShortener.Api.Mapping;

public class UrlMappingProfile : Profile
{
    public UrlMappingProfile()
    {
        CreateMap<UrlEntity, ShortenRequestVM>()
            .ForMember(d => d.Code, o => o.MapFrom(s => s.Code))
            .ForMember(d => d.ShortUrl, o => o.MapFrom((src, _, __, ctx) =>
            {
                ctx.Items.TryGetValue("BaseUrl", out var baseUrlObj);
                var baseUrl = baseUrlObj as string ?? string.Empty;
                return string.IsNullOrEmpty(baseUrl) ? src.Code : $"{baseUrl}/{src.Code}";
            }));

        CreateMap<UrlEntity, UrlEntityVM>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.Id))
            .ForMember(d => d.Code, o => o.MapFrom(s => s.Code))
            .ForMember(d => d.OriginalUrl, o => o.MapFrom(s => s.OriginalUrl))
            .ForMember(d => d.ClickCount, o => o.MapFrom(s => s.ClickCount))
            .ForMember(d => d.ShortUrl, o => o.MapFrom((src, _, __, ctx) =>
            {
                ctx.Items.TryGetValue("BaseUrl", out var baseUrlObj);
                var baseUrl = baseUrlObj as string ?? string.Empty;
                return string.IsNullOrEmpty(baseUrl) ? src.Code : $"{baseUrl}/{src.Code}";
            }))
            .ForMember(d => d.CreatedAt, o => o.MapFrom((src, _, __, ctx) =>
            {
                TimeZoneInfo tz = TimeZoneInfo.Utc;
                if (ctx.Items.TryGetValue("TimeZone", out var tzObj) && tzObj is TimeZoneInfo tzInfo)
                    tz = tzInfo;

                var utc = DateTime.SpecifyKind(src.CreatedAt, DateTimeKind.Utc);
                var converted = TimeZoneInfo.ConvertTimeFromUtc(utc, tz);
                var offset = tz.GetUtcOffset(converted);
                return new DateTimeOffset(converted, offset);
            }));
    }
}