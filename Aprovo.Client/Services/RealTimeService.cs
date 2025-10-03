using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;

namespace Aprovo.Client.Services;

public class RealTimeService
{
    private readonly NavigationManager _nav;
    private HubConnection? _hub;

    public event Action<int>? OnRequestCreated;
    public event Action<int>? OnRequestUpdated;

    public RealTimeService(NavigationManager nav)
    {
        _nav = nav;
    }

    public async Task StartAsync()
    {
        try
        {
            if (_hub != null && _hub.State == HubConnectionState.Connected) return;
            _hub = new HubConnectionBuilder()
                .WithUrl(_nav.ToAbsoluteUri("/hubs/requests"))
                .WithAutomaticReconnect()
                .Build();
            _hub.On<int>("request-created", id => OnRequestCreated?.Invoke(id));
            _hub.On<int>("request-updated", id => OnRequestUpdated?.Invoke(id));
            await _hub.StartAsync();
        }
        catch
        {
            // Ignorar errores (por ejemplo 401 antes de login). Se puede reintentar luego.
        }
    }
}
