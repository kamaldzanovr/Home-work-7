public class RemoteControl
{
    private Stack<ICommand> _history = new Stack<ICommand>();

    public void PressButton(ICommand command)
    {
        command.Execute();
        _history.Push(command);
    }

    public void PressUndo()
    {
        if (_history.Count > 0) _history.Pop().Undo();
    }
}