using System.Net;
using System.Net.Sockets;

// You can use print statements as follows for debugging, they'll be visible when running tests.
Console.WriteLine("Logs from your program will appear here!");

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

var response = CreateResponse(buffer);
socket.Send(response);

static void WriteCorrelationId(byte[] source, byte[] destination) {
    const int CorrelationIdOffset = 8;
    const int CorrelationIdSize = 4;
    const int MessageSizeBytes = 4; 

    Array.Copy(source, CorrelationIdOffset, destination, MessageSizeBytes, CorrelationIdSize);
}

static byte[] CreateResponse(byte[] request) {
    byte[] response = new byte[8];
    WriteCorrelationId(request, response);

    return response;
}
