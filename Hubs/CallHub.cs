using Microsoft.AspNetCore.SignalR;

namespace Catering.Mvc.Hubs
{
    public class CallHub : Hub
    {
        public async Task JoinCallRoom(string roomName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, roomName);

            await Clients.OthersInGroup(roomName).SendAsync(
                "UserJoined",
                Context.ConnectionId);
        }

        public async Task LeaveCallRoom(string roomName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomName);

            await Clients.OthersInGroup(roomName).SendAsync(
                "UserLeft",
                Context.ConnectionId);
        }

        public async Task SendOffer(string roomName, string offer)
        {
            await Clients.OthersInGroup(roomName).SendAsync("ReceiveOffer", offer);
        }

        public async Task SendAnswer(string roomName, string answer)
        {
            await Clients.OthersInGroup(roomName).SendAsync("ReceiveAnswer", answer);
        }

        public async Task SendIceCandidate(string roomName, string candidate)
        {
            await Clients.OthersInGroup(roomName).SendAsync("ReceiveIceCandidate", candidate);
        }
    }
}