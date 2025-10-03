using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Aprovo.Hubs;

[Authorize]
public class RequestsHub : Hub
{
}
