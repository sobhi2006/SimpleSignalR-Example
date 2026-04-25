using Microsoft.AspNetCore.SignalR;

namespace SimpleSignalR_Example.SignalR_Server.Hubs;

public class ChatHub : Hub<IChatClient>
{
    public override Task OnConnectedAsync()
    {
        Console.WriteLine($"Client connected: {Context.ConnectionId}");
        Groups.AddToGroupAsync(Context.ConnectionId, "General");
        return base.OnConnectedAsync();
    }

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        Console.WriteLine($"Client disconnected: {Context.ConnectionId}");
        Groups.RemoveFromGroupAsync(Context.ConnectionId, "General");
        return base.OnDisconnectedAsync(exception);
    }

    public async Task SendMessage(string user, string message, string groupName)
    {
        Console.WriteLine($"Received message from {user}: {message}");
        await Clients.OthersInGroup(groupName).ReceiveMessage(user, message);
    }

    public async Task JoinGroup(string groupName)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
    }
}