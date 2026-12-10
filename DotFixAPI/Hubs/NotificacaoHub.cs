using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace DotFixAPI.Hubs
{
	[Authorize]
	public class NotificacaoHub : Hub
	{
	}
}
