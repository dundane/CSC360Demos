namespace CSC360DemoDesignPatterns.TemplateMethod;

public class HauntedMansionLevel : GameLevel
{
    protected override void PrepareLevel()
    {
        Console.WriteLine("Setting the clock to midnight and dimming every lantern.");
    }

    protected override void SpawnEnemies()
    {
        Console.WriteLine("A suspicious number of animated chairs appear in the hallway.");
    }

    protected override void FightBoss()
    {
        Console.WriteLine("The opera-singing ghost challenges the hero to a high note duel.");
    }

    protected override void AwardReward()
    {
        Console.WriteLine("Reward: one ghost-proof umbrella and a slightly haunted key.");
    }
}
