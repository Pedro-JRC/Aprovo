using System.Net.Http.Json;

namespace Aprovo.Client.Services;

public class PushApi(HttpClient http, JsCookieService cookies)
{
    public record PublicKeyDto(string publicKey);
    public Task<PublicKeyDto?> GetPublicKeyAsync() => http.GetFromJsonAsync<PublicKeyDto>("/api/push/public-key");

    public record SubscribeDto(string Endpoint, string P256dh, string Auth);
    public async Task<bool> SubscribeAsync(SubscribeDto dto)
    {
        var token = await cookies.GetAsync("XSRF-TOKEN");
        var req = new HttpRequestMessage(HttpMethod.Post, "/api/push/subscribe") { Content = JsonContent.Create(dto) };
        if (!string.IsNullOrEmpty(token)) req.Headers.Add("X-CSRF-TOKEN", token);
        var resp = await http.SendAsync(req);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> UnsubscribeAsync(string endpoint)
    {
        var token = await cookies.GetAsync("XSRF-TOKEN");
        var req = new HttpRequestMessage(HttpMethod.Post, "/api/push/unsubscribe") { Content = JsonContent.Create(endpoint) };
        if (!string.IsNullOrEmpty(token)) req.Headers.Add("X-CSRF-TOKEN", token);
        var resp = await http.SendAsync(req);
        return resp.IsSuccessStatusCode;
    }
}
