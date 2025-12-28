using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

var ipEndPoint = new IPEndPoint(IPAddress.Loopback, 8888);
var listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
listener.Bind(ipEndPoint);
listener.Listen(1);

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("Server started");
Console.ResetColor();

while (true)
{
    var client = listener.Accept();
    var _ = Task.Run(() =>
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Client connected");
        Console.ResetColor();
        
        var buffer = Encoding.UTF8.GetBytes("Hello World!");
        client.Send(buffer);
        while (true)
        {
            var bytes = client.Receive(buffer);
            var message = Encoding.UTF8.GetString(buffer, 0, bytes);
            if (message == "exit") break;
            Console.WriteLine(message);
        }
        
        client.Shutdown(SocketShutdown.Both);
        client.Close();
        
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Client disconnected");
        Console.ResetColor();
    });
}