namespace CSC360DemoDesignPatterns.CommandUndo;

public class CommandHistory
{
    private readonly Stack<IUndoableCommand> undoStack = new();
    private readonly Stack<IUndoableCommand> redoStack = new();

    public bool CanUndo => undoStack.Count > 0;
    public bool CanRedo => redoStack.Count > 0;

    public void Execute(IUndoableCommand command)
    {
        command.Execute();
        undoStack.Push(command);
        redoStack.Clear();
    }

    public bool Undo()
    {
        if (!CanUndo)
        {
            return false;
        }

        IUndoableCommand command = undoStack.Pop();
        command.Undo();
        redoStack.Push(command);
        return true;
    }

    public bool Redo()
    {
        if (!CanRedo)
        {
            return false;
        }

        IUndoableCommand command = redoStack.Pop();
        command.Execute();
        undoStack.Push(command);
        return true;
    }
}
