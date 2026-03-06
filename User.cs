public abstract class User
{
    protected IMediator _mediator;
    public string Name { get; protected set; }

    public User(IMediator mediator, string name)
    {
        _mediator = mediator;
        Name = name;
    }

    public abstract void Send(string msg, string to = null);
    public abstract void Receive(string msg, string from);
}

public class ChatUser : User
{
    public ChatUser(IMediator m, string n) : base(m, n) { }

    public override void Send(string msg, string to = null) => _mediator.SendMessage(msg, this, to);
    public override void Receive(string msg, string from) => 
        Console.WriteLine($"{Name} получил от {from}: {msg}");
}