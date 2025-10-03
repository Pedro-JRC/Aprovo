using System.Net.Http.Json;

namespace Aprovo.Client.Services;

public class AdminApi(HttpClient http, JsCookieService cookies)
{
    public record UserVm(string Id, string? UserName, string? Email, string[] Roles, string[] DirectPermissions, string[] RolePermissions, string[] EffectivePermissions);
    public record RoleVm(string Id, string Name, string[] Permissions);
    public record PermissionVm(string Key, string Label, string Group);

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

    public Task<List<UserVm>?> GetUsersAsync() => http.GetFromJsonAsync<List<UserVm>>("/api/admin/users");
    public Task<List<RoleVm>?> GetRolesAsync() => http.GetFromJsonAsync<List<RoleVm>>("/api/admin/roles");
    public Task<List<PermissionVm>?> GetPermissionsAsync() => http.GetFromJsonAsync<List<PermissionVm>>("/api/admin/permissions");

    public async Task<bool> CreateUserAsync(string userName, string email, string password, IEnumerable<string> roles, IEnumerable<string> permissions)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, "/api/admin/users")
        {
            Content = JsonContent.Create(new { UserName = userName, Email = email, Password = password, Roles = roles, Permissions = permissions })
        };
        await WithCsrfAsync(req); var resp = await http.SendAsync(req); return resp.IsSuccessStatusCode;
    }

    public async Task<bool> CreateRoleAsync(string name)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, "/api/admin/roles") { Content = JsonContent.Create(new { Name = name }) };
        await WithCsrfAsync(req); var resp = await http.SendAsync(req); return resp.IsSuccessStatusCode;
    }

    public async Task<bool> SetUserRolesAsync(string id, IEnumerable<string> roles)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, $"/api/admin/users/{id}/roles") { Content = JsonContent.Create(new { Roles = roles }) };
        await WithCsrfAsync(req); var resp = await http.SendAsync(req); return resp.IsSuccessStatusCode;
    }

    public async Task<bool> SetUserPermissionsAsync(string id, IEnumerable<string> permissions)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, $"/api/admin/users/{id}/permissions") { Content = JsonContent.Create(new { Permissions = permissions }) };
        await WithCsrfAsync(req); var resp = await http.SendAsync(req); return resp.IsSuccessStatusCode;
    }

    public async Task<bool> SetRolePermissionsAsync(string name, IEnumerable<string> permissions)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, $"/api/admin/roles/{name}/permissions") { Content = JsonContent.Create(new { Permissions = permissions }) };
        await WithCsrfAsync(req); var resp = await http.SendAsync(req); return resp.IsSuccessStatusCode;
    }
}
