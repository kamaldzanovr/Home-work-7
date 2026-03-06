using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Умный дом (Команда) ===");
        Light livingRoomLight = new Light();
        RemoteControl remote = new RemoteControl();

        ICommand lightOn = new LightOnCommand(livingRoomLight);
        remote.PressButton(lightOn);
        
        Thermostat term = new Thermostat();
        ICommand tempUp = new TempChangeCommand(term, 25);
        remote.PressButton(tempUp);

        Console.WriteLine("Отмена последнего действия...");
        remote.PressUndo();

        Console.WriteLine("\n=== Чат (Посредник) ===");
        ChatRoom chat = new ChatRoom();

        User user1 = new ChatUser(chat, "Расул");
        User user2 = new ChatUser(chat, "Айтаир");
        User user3 = new ChatUser(chat, "Бот");

        chat.AddUser(user1);
        chat.AddUser(user2);
        chat.AddUser(user3);

        user1.Send("Всем привет!");
        user2.Send("Привет, Расул!", "Расул");

        Console.ReadKey();
    }
}