using System.Net.Http.Json;
using Aprovo.Contracts.Dtos;

namespace Aprovo.Client.Services;

public class RequestsApi(HttpClient http, JsCookieService cookies)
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

    public async Task<int?> CreateAsync(CreateRequestDto dto)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, "/api/requests") { Content = JsonContent.Create(dto) };
        await WithCsrfAsync(req);
        var resp = await http.SendAsync(req);
        if (!resp.IsSuccessStatusCode) return null;
        var created = await resp.Content.ReadFromJsonAsync<Dictionary<string, int>>();
        return created is not null && created.TryGetValue("id", out var id) ? id : null;
    }

    public Task<List<RequestsMineItemDto>?> MineAsync() => http.GetFromJsonAsync<List<RequestsMineItemDto>>("/api/requests/mine");

    public Task<RequestDetailDto?> GetByIdAsync(int id) => http.GetFromJsonAsync<RequestDetailDto>($"/api/requests/{id}");

    public async Task<List<ReadyMineRowDto>?> ReadyMineAsync() => await http.GetFromJsonAsync<List<ReadyMineRowDto>>("/api/requests/ready-mine");

    public async Task<bool> MarkPickedUpAsync(int id)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, $"/api/requests/{id}/mark-pickedup");
        await WithCsrfAsync(req);
        var resp = await http.SendAsync(req);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> EnterCodesAsync(int id, IEnumerable<EnterCodeDto> items)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, $"/api/requests/{id}/enter-codes") { Content = JsonContent.Create(items) };
        await WithCsrfAsync(req);
        var resp = await http.SendAsync(req);
        return resp.IsSuccessStatusCode;
    }

    public async Task<int?> CreateV2Async(CreateRequestV2Dto dto)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, "/api/requests") { Content = JsonContent.Create(dto) };
        await WithCsrfAsync(req);
        var resp = await http.SendAsync(req);
        if (!resp.IsSuccessStatusCode) return null;
        var created = await resp.Content.ReadFromJsonAsync<Dictionary<string, int>>();
        return created is not null && created.TryGetValue("id", out var id) ? id : null;
    }

    public async Task<Aprovo.Client.Shared.RequestDetailExt?> GetDetailExtAsync(int id)
        => await http.GetFromJsonAsync<Aprovo.Client.Shared.RequestDetailExt>($"/api/requests/{id}/detail-ext");
}
