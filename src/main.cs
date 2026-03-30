using System.Net;
using System.Net.Sockets;

// You can use print statements as follows for debugging, they'll be visible when running tests.
Console.WriteLine("Logs from your program will appear here!");

// TODO: Uncomment the code below to pass the first stage
TcpListener server = new TcpListener(IPAddress.Any, 9092);
server.Start();

Console.WriteLine("Waiting for client...");
var socket = server.AcceptSocket(); 

Console.WriteLine("Client connected!");

var buffer = new byte[1024];

Console.WriteLine("Waiting for data...");
socket.Receive(buffer);

Console.WriteLine("Data received!");

// Extract correlationId (Int32) from request for verification/logging
// var span = buffer.AsSpan(8, 4);
// int correlationId = BinaryPrimitives.ReadInt32BigEndian(span);
// Console.WriteLine(correlationId);

byte[] response = new byte[8];
Array.Copy(buffer, 8, response, 4, 4);
socket.Send(response);