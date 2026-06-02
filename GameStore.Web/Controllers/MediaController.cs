using Microsoft.AspNetCore.Mvc;

namespace GameStore.Web.Controllers;

[Route("media")]
public class MediaController : Controller
{
    #region Fields

    private static readonly HttpClient InsecureHttpClient = new(new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (_, _, _, _) => true
    });

    #endregion

    #region Actions

    [HttpGet("image")]
    public async Task<IActionResult> Image([FromQuery] string? url)
    {
        if (string.IsNullOrWhiteSpace(url) || !Uri.TryCreate(url, UriKind.Absolute, out var source))
            return NotFound();

        if (source.Scheme != Uri.UriSchemeHttp && source.Scheme != Uri.UriSchemeHttps)
            return NotFound();

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, source);
            request.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 Chrome/120.0.0.0 Safari/537.36");
            using var response = await InsecureHttpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, HttpContext.RequestAborted);

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var contentType = response.Content.Headers.ContentType?.ToString();
            if (string.IsNullOrWhiteSpace(contentType) || !contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                contentType = "image/jpeg";

            var stream = await response.Content.ReadAsStreamAsync(HttpContext.RequestAborted);
            return File(stream, contentType);
        }
        catch
        {
            return NotFound();
        }
    }

    #endregion
}
