namespace CSC360DemoDesignPatterns.TemplateMethod;

public class SpaceStationLevel : GameLevel
{
    protected override void PrepareLevel()
    {
        Console.WriteLine("Booting the station, sealing the airlocks, and starting the countdown.");
    }

    protected override void IntroduceLevel()
    {
        Console.WriteLine("A robot voice announces: 'Welcome aboard. Please ignore the blinking red light.'");
    }

    protected override void SpawnEnemies()
    {
        Console.WriteLine("Three moon roombas roll out with unusually confident beeps.");
    }

    protected override void FightBoss()
    {
        Console.WriteLine("The station's giant vacuum bot attempts to clean up the hero.");
    }

    protected override void AwardReward()
    {
        Console.WriteLine("Reward: a jetpack with 12% battery and unlimited optimism.");
    }
}
