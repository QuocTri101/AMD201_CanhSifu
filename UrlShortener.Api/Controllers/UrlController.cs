using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using UrlShortener.Api.Repositories;
using UrlShortener.Api.Models;
using UrlShortener.Api.Models.ViewModels;

namespace UrlShortener.Api.Controllers;

[ApiController]
[Route("api/url")]
public class UrlController : ControllerBase
{
    private readonly IUrlRepository _repo;
    private readonly IMapper _mapper;

    public UrlController(IUrlRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    // ✅ Endpoint: POST /api/url/shorten
    [HttpPost("shorten")]
    public async Task<IActionResult> Shorten([FromBody] ShortenRequest req)
    {
        if (req == null || string.IsNullOrWhiteSpace(req.Url))
            return BadRequest(new { error = "URL is required" });

        if (!Uri.IsWellFormedUriString(req.Url, UriKind.Absolute))
            return BadRequest(new { error = "Invalid URL" });

        var entity = await _repo.CreateAsync(req.Url);
        var baseUrl = $"{Request.Scheme}://{Request.Host}";

        var vm = _mapper.Map<ShortenRequestVM>(entity, opts => { opts.Items["BaseUrl"] = baseUrl; });
        return Ok(vm);
    }

    // ✅ Endpoint: GET /{code}
    [HttpGet("/{code}")]
    public async Task<IActionResult> RedirectToOriginal(string code)
    {
        var entity = await _repo.GetByCodeAsync(code);
        if (entity == null)
            return NotFound();

        await _repo.IncrementClickCountAsync(code);
        return Redirect(entity.OriginalUrl);
    }

    // ✅ Endpoint: GET /api/url/history
    // Returns history with CreatedAt converted to Vietnam time (ISO 8601 with +07:00 offset)
    [HttpGet("history")]
    public async Task<IActionResult> GetHistory()
    {
        var items = await _repo.GetAllAsync();

        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var tz = ResolveVietnamTimeZone();

        var result = items
            .Select(e => _mapper.Map<UrlEntityVM>(e, opts => { opts.Items["BaseUrl"] = baseUrl; opts.Items["TimeZone"] = tz; }))
            .ToList();

        return Ok(result);
    }

    // Delete by Id (called from UI)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _repo.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }

    // Try Windows ID first, then IANA — fallback to UTC if neither found.
    private static TimeZoneInfo ResolveVietnamTimeZone()
    {
        // Windows ID for Vietnam / Southeast Asia
        const string windowsId = "SE Asia Standard Time";
        // IANA ID (Linux/macOS)
        const string ianaId = "Asia/Ho_Chi_Minh";

        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(windowsId);
        }
        catch
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(ianaId);
            }
            catch
            {
                return TimeZoneInfo.Utc;
            }
        }
    }
}