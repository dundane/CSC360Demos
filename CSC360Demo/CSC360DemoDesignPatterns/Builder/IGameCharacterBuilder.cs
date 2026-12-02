namespace CSC360DemoDesignPatterns.Builder;

public interface IGameCharacterBuilder
{
    void Reset();
    void SetName(string name);
    void SetArmor(string armor);
    void SetWeapon(string weapon);
    void SetSpecialMove(string specialMove);
    GameCharacter Build();
}
