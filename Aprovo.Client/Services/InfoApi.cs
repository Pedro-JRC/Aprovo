using System.Net.Http.Json;

namespace Aprovo.Client.Services;

public class InfoApi(HttpClient http)
{
    public Task<InfoDto?> GetAsync() => http.GetFromJsonAsync<InfoDto>("/api/info");

    public class InfoDto
    {
        public string? App { get; set; }
        public string? Version { get; set; }
        public string? Framework { get; set; }
        public string? OS { get; set; }
        public DateTimeOffset TimeUtc { get; set; }
    }
}
