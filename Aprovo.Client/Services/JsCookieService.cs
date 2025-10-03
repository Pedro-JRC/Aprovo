using Microsoft.JSInterop;

namespace Aprovo.Client.Services;

public class JsCookieService(IJSRuntime js)
{
    public async Task<string?> GetAsync(string name)
        => await js.InvokeAsync<string?>("aprovo.getCookie", name);
}
