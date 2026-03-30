using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Text;

// You can use print statements as follows for debugging, they'll be visible when running tests.
Console.WriteLine("Logs from your program will appear here!");

// TODO: Uncomment the code below to pass the first stage
TcpListener server = new TcpListener(IPAddress.Any, 9092);
server.Start();
var socket = server.AcceptSocket(); // wait for client

var buffer = new byte[1024];
socket.Receive(buffer);
// var span = buffer.AsSpan(8, 4);
// int correlationId = BinaryPrimitives.ReadInt32BigEndian(span);
// Console.WriteLine(correlationId);
byte[] response = new byte[8];
Array.Copy(buffer, 8, response, 4, 4);
socket.Send(response);