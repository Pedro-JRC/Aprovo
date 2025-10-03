using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace Aprovo.Client.Services;

public class AuthStateProvider : AuthenticationStateProvider
{
    private readonly AuthApi _auth;
    private ClaimsPrincipal _user = new(new ClaimsIdentity());

    public AuthStateProvider(AuthApi auth)
    {
        _auth = auth;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            var me = await _auth.MeAsync();
            if (me is not null)
            {
                var identity = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, me.Id),
                    new Claim(ClaimTypes.Name, me.UserName ?? me.Email ?? me.Id)
                }
                .Concat(me.Roles.Select(r => new Claim(ClaimTypes.Role, r)))
                , authenticationType: "Cookies");
                _user = new ClaimsPrincipal(identity);
            }
            else
            {
                _user = new ClaimsPrincipal(new ClaimsIdentity());
            }
        }
        catch
        {
            _user = new ClaimsPrincipal(new ClaimsIdentity());
        }
        return new AuthenticationState(_user);
    }

    public void NotifyLogin() => NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    public void NotifyLogout()
    {
        _user = new ClaimsPrincipal(new ClaimsIdentity());
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_user)));
    }
}
