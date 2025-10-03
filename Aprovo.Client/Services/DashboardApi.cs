using System.Net.Http.Json;
using System.Web;
using Aprovo.Contracts.Dtos;

namespace Aprovo.Client.Services;

public class DashboardApi(HttpClient http)
{
    public Task<DashboardDto?> GetAsync(DateOnly? from = null, DateOnly? to = null, string? technicianId = null)
    {
        var qs = HttpUtility.ParseQueryString(string.Empty);
        if (from is not null) qs["from"] = from.Value.ToString("yyyy-MM-dd");
        if (to is not null) qs["to"] = to.Value.ToString("yyyy-MM-dd");
        if (!string.IsNullOrWhiteSpace(technicianId)) qs["technicianId"] = technicianId;
        var url = "/api/dashboard" + (qs.Count > 0 ? "?" + qs.ToString() : string.Empty);
        return http.GetFromJsonAsync<DashboardDto>(url);
    }
}
