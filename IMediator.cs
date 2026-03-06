using System;

namespace SmartHomeSystem.Mediator
{
    public interface IMediator
    {
        void SendMessage(string msg, User sender, string recipientName = null);
        void AddUser(User user);
    }
}