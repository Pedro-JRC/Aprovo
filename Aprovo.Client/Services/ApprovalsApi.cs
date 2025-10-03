using System.Net.Http.Json;
using Aprovo.Contracts.Dtos;

namespace Aprovo.Client.Services;

public class ApprovalsApi(HttpClient http, JsCookieService cookies)
{
    private async Task EnsureCsrfAsync()
    {
        var token = await cookies.GetAsync("XSRF-TOKEN");
        if (string.IsNullOrEmpty(token))
        {
            try { await http.GetAsync("/api/auth/csrf"); } catch { }
        }
    }

    public Task<List<ApprovalsPendingRowDto>?> PendingAsync() => http.GetFromJsonAsync<List<ApprovalsPendingRowDto>>("/api/approvals/pending");
    public async Task<bool> ApproveAsync(int id)
    {
        await EnsureCsrfAsync();
        var token = await cookies.GetAsync("XSRF-TOKEN");
        var req = new HttpRequestMessage(HttpMethod.Post, $"/api/approvals/{id}/approve");
        if (!string.IsNullOrEmpty(token)) req.Headers.Add("X-CSRF-TOKEN", token);
        var resp = await http.SendAsync(req);
        return resp.IsSuccessStatusCode;
    }
}
