namespace CSC360DemoDesignPatterns.CommandUndo;

public class AdventureCharacter
{
    public int X { get; private set; }
    public int Y { get; private set; }
    public string Facing { get; private set; } = "East";

    public CharacterState CaptureState()
    {
        return new CharacterState(X, Y, Facing);
    }

    public void Move(int horizontalDistance, int verticalDistance)
    {
        X += horizontalDistance;
        Y += verticalDistance;
    }

    public void TurnTo(string direction)
    {
        Facing = direction;
    }

    public void RestoreState(CharacterState state)
    {
        X = state.X;
        Y = state.Y;
        Facing = state.Facing;
    }

    public override string ToString()
    {
        return $"position=({X}, {Y}), facing={Facing}";
    }
}
