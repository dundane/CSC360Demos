namespace CSC360DemoDesignPatterns.CommandUndo;

public class MoveCharacterCommand : IUndoableCommand
{
    private readonly AdventureCharacter character;
    private readonly int horizontalDistance;
    private readonly int verticalDistance;
    private CharacterState previousState;

    public MoveCharacterCommand(AdventureCharacter character, int horizontalDistance, int verticalDistance)
    {
        this.character = character;
        this.horizontalDistance = horizontalDistance;
        this.verticalDistance = verticalDistance;
    }

    public void Execute()
    {
        previousState = character.CaptureState();
        character.Move(horizontalDistance, verticalDistance);
    }

    public void Undo()
    {
        character.RestoreState(previousState);
    }
}
