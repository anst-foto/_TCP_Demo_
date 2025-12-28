using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

var ipEndPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8888);
var server = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
server.Connect(ipEndPoint);

var buffer = new byte[1024];
var bytes = server.Receive(buffer);
var message = Encoding.UTF8.GetString(buffer, 0, bytes);
Console.WriteLine(message);

while (true)
{
    Console.Write("> ");
    message = Console.ReadLine();
    buffer = Encoding.UTF8.GetBytes(message);
    server.Send(buffer);
    if (message == "exit") break;
}

server.Shutdown(SocketShutdown.Both);
server.Close();