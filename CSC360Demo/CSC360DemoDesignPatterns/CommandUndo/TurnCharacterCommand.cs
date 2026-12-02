namespace CSC360DemoDesignPatterns.CommandUndo;

public class TurnCharacterCommand : IUndoableCommand
{
    private readonly AdventureCharacter character;
    private readonly string direction;
    private CharacterState previousState;

    public TurnCharacterCommand(AdventureCharacter character, string direction)
    {
        this.character = character;
        this.direction = direction;
    }

    public void Execute()
    {
        previousState = character.CaptureState();
        character.TurnTo(direction);
    }

    public void Undo()
    {
        character.RestoreState(previousState);
    }
}
