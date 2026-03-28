using System.Net;
using System.Net.Sockets;
using System.Text;

// You can use print statements as follows for debugging, they'll be visible when running tests.
Console.WriteLine("Logs from your program will appear here!");

// TODO: Uncomment the code below to pass the first stage
TcpListener server = new TcpListener(IPAddress.Any, 9092);
server.Start();
var socket = server.AcceptSocket(); // wait for client
socket.Send([0, 0, 0, 0, 0, 0, 0, 7]);