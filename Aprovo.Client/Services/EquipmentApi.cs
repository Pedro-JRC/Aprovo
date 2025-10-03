using System.Net.Http.Json;
using Aprovo.Contracts.Dtos;

namespace Aprovo.Client.Services;

public class EquipmentApi(HttpClient http, JsCookieService cookies)
{
    private async Task EnsureCsrfAsync()
    {
        var token = await cookies.GetAsync("XSRF-TOKEN");
        if (string.IsNullOrEmpty(token))
        {
            try { await http.GetAsync("/api/auth/csrf"); } catch { }
        }
    }

    private async Task<HttpRequestMessage> WithCsrfAsync(HttpRequestMessage req)
    {
        await EnsureCsrfAsync();
        var token = await cookies.GetAsync("XSRF-TOKEN");
        if (!string.IsNullOrEmpty(token)) req.Headers.Add("X-CSRF-TOKEN", token);
        return req;
    }

    public Task<EquipmentPagedResult?> ListAsync(string? q = null, string sort = "name", string dir = "asc", int page = 1, int pageSize = 10)
        => http.GetFromJsonAsync<EquipmentPagedResult>($"/api/equipment?q={Uri.EscapeDataString(q ?? string.Empty)}&sort={sort}&dir={dir}&page={page}&pageSize={pageSize}");

    public Task<List<EquipmentSearchResultDto>?> SearchAsync(string q)
        => http.GetFromJsonAsync<List<EquipmentSearchResultDto>>($"/api/equipment/search?q={Uri.EscapeDataString(q)}");

    public async Task<EquipmentDto?> CreateAsync(EquipmentCreateDto dto)
    {
        var req = await WithCsrfAsync(new HttpRequestMessage(HttpMethod.Post, "/api/equipment") { Content = JsonContent.Create(dto) });
        var resp = await http.SendAsync(req);
        if (!resp.IsSuccessStatusCode) return null;
        return await resp.Content.ReadFromJsonAsync<EquipmentDto>();
    }

    public async Task<bool> UpdateAsync(int id, EquipmentUpdateDto dto)
    {
        var req = await WithCsrfAsync(new HttpRequestMessage(HttpMethod.Put, $"/api/equipment/{id}") { Content = JsonContent.Create(dto) });
        var resp = await http.SendAsync(req);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var req = await WithCsrfAsync(new HttpRequestMessage(HttpMethod.Delete, $"/api/equipment/{id}"));
        var resp = await http.SendAsync(req);
        return resp.IsSuccessStatusCode;
    }
}
