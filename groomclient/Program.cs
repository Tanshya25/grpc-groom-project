using Grpc.Net.Client;
using gRoom.gRPC.Messages;
using System.Runtime.CompilerServices;

using var channel = GrpcChannel.ForAddress("https://localhost:5089");
var client=new Groom.GroomClient(channel);
Console.Write("Enter room name to register: ");
var roomName=Console.ReadLine();
var resp=client.RegisterToRoom(new RoomRegistrationRequest { RoomName=roomName});
Console.WriteLine($"Room Id: {resp.RoomId}");

Console.Read();
