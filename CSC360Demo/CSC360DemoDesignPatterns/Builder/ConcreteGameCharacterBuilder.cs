namespace CSC360DemoDesignPatterns.Builder;

public class ConcreteGameCharacterBuilder : IGameCharacterBuilder
{
    private GameCharacter character = new();

    public void Reset()
    {
        character = new GameCharacter();
    }

    public void SetName(string name)
    {
        character.Name = name;
    }

    public void SetArmor(string armor)
    {
        character.Armor = armor;
    }

    public void SetWeapon(string weapon)
    {
        character.Weapon = weapon;
    }

    public void SetSpecialMove(string specialMove)
    {
        character.SpecialMove = specialMove;
    }

    public GameCharacter Build()
    {
        GameCharacter completedCharacter = character;
        Reset();
        return completedCharacter;
    }
}
