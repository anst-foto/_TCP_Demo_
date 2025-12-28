using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

var ipEndPoint = new IPEndPoint(IPAddress.Loopback, 8888);
var listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
listener.Bind(ipEndPoint);
listener.Listen(10);

while (true)
{
    var client = listener.Accept();
    var _ = Task.Run(() =>
    {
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
    });
}