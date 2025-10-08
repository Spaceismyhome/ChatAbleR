using Microsoft.AspNetCore.SignalR;
using ChatAbleR.Models;
using ChatAbleR.Db;

namespace ChatAbleR.Hubs;

public class ChatHub(ChatContext context) : Hub
{
    private readonly ChatContext? _context;
    public async Task SendMessage(string user, string message)
    {
        var msg = new Message { Sender = user, Content = message };
        _context.Messages.Add(msg);
        await _context.SaveChangesAsync();

        //await Clients.All.SendAsync("ReceiveMessage", user, message);
        await Clients.All.SendAsync("ReceiveMessage", user, message, msg.SentAt);
    }
}
