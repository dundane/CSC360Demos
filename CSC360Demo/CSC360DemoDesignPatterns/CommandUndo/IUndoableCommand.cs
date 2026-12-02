namespace CSC360DemoDesignPatterns.CommandUndo;

public interface IUndoableCommand
{
    void Execute();
    void Undo();
}
