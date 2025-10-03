using System.Net.Http.Json;
using Aprovo.Contracts.Dtos;

namespace Aprovo.Client.Services;

public class AuthApi(HttpClient http, JsCookieService cookies)
{
    public async Task<bool> LoginAsync(string userName, string password)
    {
        var resp = await http.PostAsJsonAsync("/api/auth/login", new LoginRequest { UserName = userName, Password = password });
        return resp.IsSuccessStatusCode;
    }

    public async Task LogoutAsync()
    {
        var token = await cookies.GetAsync("XSRF-TOKEN");
        var req = new HttpRequestMessage(HttpMethod.Post, "/api/auth/logout");
        if (!string.IsNullOrEmpty(token)) req.Headers.Add("X-CSRF-TOKEN", token);
        await http.SendAsync(req);
    }

    public async Task GetCsrfAsync()
    {
        try { await http.GetFromJsonAsync<Dictionary<string, string>>("/api/auth/csrf"); } catch { }
    }

    public record MeDto(string Id, string? UserName, string? Email, IEnumerable<string> Roles, IEnumerable<string>? Permissions);
    public async Task<MeDto?> MeAsync() => await http.GetFromJsonAsync<MeDto>("/api/auth/me");
}
