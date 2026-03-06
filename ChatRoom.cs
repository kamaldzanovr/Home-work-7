using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartHomeSystem.Mediator
{
    public class ChatRoom : IMediator
    {
        private List<User> _users = new List<User>();

        public void AddUser(User user)
        {
            _users.Add(user);
            Console.WriteLine($"[СИСТЕМА]: Пользователь {user.Name} присоединился к чату.");
        }

        public void SendMessage(string msg, User sender, string recipientName = null)
        {
            if (!_users.Contains(sender)) 
            {
                Console.WriteLine($"Ошибка: {sender.Name} не может писать, пока не войдет в чат.");
                return;
            }

            if (string.IsNullOrEmpty(recipientName))
            {
                foreach (var u in _users.Where(u => u != sender))
                    u.Receive(msg, sender.Name);
            }
            else
            {
                var receiver = _users.FirstOrDefault(u => u.Name == recipientName);
                if (receiver != null)
                    receiver.Receive(msg + " (L)", sender.Name);
                else
                    Console.WriteLine("Ошибка: Пользователь не найден.");
            }
        }
    }
}