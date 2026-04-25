namespace SimpleSignalR_Example.SignalR_Server.Hubs;

public interface IChatClient
{
    Task ReceiveMessage(string user, string message);
    Task JoinGroup(string groupName);
}