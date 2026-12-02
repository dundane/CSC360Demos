namespace CSC360DemoDesignPatterns.Builder;

public class GameCharacterDirector
{
    public GameCharacter BuildKnight(IGameCharacterBuilder builder)
    {
        builder.Reset();
        builder.SetName("Sir Build-a-Lot");
        builder.SetArmor("Dragon-scale plate");
        builder.SetWeapon("Oversized hammer");
        builder.SetSpecialMove("The Legendary Bonk");
        return builder.Build();
    }

    public GameCharacter BuildRogue(IGameCharacterBuilder builder)
    {
        builder.Reset();
        builder.SetName("Sneaky Pete");
        builder.SetArmor("Cloak of Convenient Shadows");
        builder.SetWeapon("Two suspiciously tiny daggers");
        builder.SetSpecialMove("Now You See Me, Now You Don't");
        return builder.Build();
    }
}
