using System.Net.Http.Json;
using Aprovo.Contracts.Dtos;

namespace Aprovo.Client.Services;

public class WarehouseApi(HttpClient http, JsCookieService cookies)
{
    public Task<List<WarehouseApprovedRowDto>?> ApprovedAsync() => http.GetFromJsonAsync<List<WarehouseApprovedRowDto>>("/api/warehouse/approved");
    public Task<List<WarehouseSearchingRowDto>?> SearchingAsync() => http.GetFromJsonAsync<List<WarehouseSearchingRowDto>>("/api/warehouse/searching");
    public Task<List<WarehouseCodesEnteredRowDto>?> CodesEnteredAsync() => http.GetFromJsonAsync<List<WarehouseCodesEnteredRowDto>>("/api/warehouse/codes-entered");
    public Task<List<WarehouseExitReadyRowDto>?> ExitReadyAsync() => http.GetFromJsonAsync<List<WarehouseExitReadyRowDto>>("/api/warehouse/exit-ready");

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

    public async Task<bool> SetSearchingAsync(int id)
    {
        var req = await WithCsrfAsync(new HttpRequestMessage(HttpMethod.Post, $"/api/warehouse/{id}/set-searching"));
        return (await http.SendAsync(req)).IsSuccessStatusCode;
    }
    public async Task<bool> SetReadyAsync(int id)
    {
        var req = await WithCsrfAsync(new HttpRequestMessage(HttpMethod.Post, $"/api/warehouse/{id}/set-ready"));
        return (await http.SendAsync(req)).IsSuccessStatusCode;
    }
    public async Task<bool> MarkExitReadyAsync(int id)
    {
        var req = await WithCsrfAsync(new HttpRequestMessage(HttpMethod.Post, $"/api/warehouse/{id}/mark-exit-ready"));
        return (await http.SendAsync(req)).IsSuccessStatusCode;
    }
    public async Task<bool> MarkCompletedAsync(int id)
    {
        var req = await WithCsrfAsync(new HttpRequestMessage(HttpMethod.Post, $"/api/warehouse/{id}/mark-completed"));
        return (await http.SendAsync(req)).IsSuccessStatusCode;
    }
}
