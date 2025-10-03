using Microsoft.JSInterop;

namespace Aprovo.Client.Services;

public class ThemeService(IJSRuntime js)
{
    public async Task<string> GetAsync() => await js.InvokeAsync<string>("aprovo.getTheme");
    public async Task SetAsync(string theme) => await js.InvokeVoidAsync("aprovo.setTheme", theme);
}
