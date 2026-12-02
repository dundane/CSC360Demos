namespace CSC360DemoDesignPatterns.TemplateMethod;

public abstract class GameLevel
{
    public void PlayLevel()
    {
        Console.WriteLine($"Starting {GetType().Name}.");
        PrepareLevel();
        IntroduceLevel();
        SpawnEnemies();
        FightBoss();
        AwardReward();
        Console.WriteLine($"Finished {GetType().Name}.\n");
    }

    protected abstract void PrepareLevel();
    protected abstract void SpawnEnemies();
    protected abstract void FightBoss();

    protected virtual void IntroduceLevel()
    {
        Console.WriteLine("The level title appears, and the adventure begins!");
    }

    protected virtual void AwardReward()
    {
        Console.WriteLine("The hero receives a shiny participation trophy.");
    }
}
