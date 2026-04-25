using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SimpleSignalR_Example.SignalR_Server.Hubs;

namespace SimpleSignalR_Example.SignalR_Server;

public partial class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddSignalR();

        var app = builder.Build();
        app.MapHub<ChatHub>("/chat");

        app.Run();
    }
}