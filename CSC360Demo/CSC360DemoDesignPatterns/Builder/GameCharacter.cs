namespace CSC360DemoDesignPatterns.Builder;

public class GameCharacter
{
    public string Name { get; set; } = string.Empty;
    public string Armor { get; set; } = string.Empty;
    public string Weapon { get; set; } = string.Empty;
    public string SpecialMove { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"{Name}: armor={Armor}, weapon={Weapon}, special move={SpecialMove}";
    }
}
