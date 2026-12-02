namespace CSC360DemoDesignPatterns.Visitor;

public class ScoreVisitor : IGameObjectVisitor
{
    public int Score { get; private set; }

    public void Visit(Dragon dragon)
    {
        int points = dragon.ThreatLevel * 100;
        Score += points;
        Console.WriteLine($"Defeating {dragon.Name} (threat {dragon.ThreatLevel}) earns {points} points.");
    }

    public void Visit(TreasureChest treasureChest)
    {
        Score += treasureChest.GoldPieces;
        Console.WriteLine($"Opening a chest earns {treasureChest.GoldPieces} points.");
    }
}
