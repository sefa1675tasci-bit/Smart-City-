using Microsoft.AspNetCore.SignalR;

namespace SmartCity.API.Hubs;


public class CityHub : Hub
{
    public async Task SendSystemUpdate(string message)
    {
        await Clients.All.SendAsync("ReceiveSystemUpdate", message);
    }
}