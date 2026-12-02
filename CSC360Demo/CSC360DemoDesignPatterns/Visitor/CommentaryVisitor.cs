namespace CSC360DemoDesignPatterns.Visitor;

public class CommentaryVisitor : IGameObjectVisitor
{
    public void Visit(Dragon dragon)
    {
        Console.WriteLine($"Commentary: {dragon.Name} looks scary, but it clearly needs a nap.");
    }

    public void Visit(TreasureChest treasureChest)
    {
        Console.WriteLine($"Commentary: {treasureChest.GoldPieces} gold pieces! Remember to declare those to the guild.");
    }
}
