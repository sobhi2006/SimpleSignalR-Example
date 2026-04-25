using Microsoft.AspNetCore.SignalR.Client;

namespace SignalR_Client;

public class Program
{
    public static async Task Main(string[] args)
    {
        Console.WriteLine("Please Enter your name?");
        var userName = Console.ReadLine();

        var con = new HubConnectionBuilder()
            .WithUrl("http://localhost:5000/chat")
            .Build();

        await con.StartAsync();

        con.On("ReceiveMessage", (string user, string message) =>
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"{user}{message}\n");
            Console.ForegroundColor = ConsoleColor.White;
        });

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\nLet's go to Start Chat:\n");
        Console.ForegroundColor = ConsoleColor.White;


        while (true)
        {
            var msg = Console.ReadLine();

            int currentCursor = Console.CursorTop;
            Console.SetCursorPosition(0, currentCursor - 1);
            Console.Write(new string(' ', Console.WindowWidth));
            Console.SetCursorPosition(0, currentCursor - 1);
            Console.WriteLine();
            var from = userName!.PadRight(75, ' ') + DateTime.Now.ToString("HH:mm:ss") + '\n';
            await con.InvokeAsync("SendMessage", from,
                                                            msg, "General");
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.Write(from);
            Console.WriteLine(msg + Environment.NewLine);
            Console.ForegroundColor = ConsoleColor.White;
        }
    }
}