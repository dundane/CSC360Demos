namespace CSC360DemoDesignPatterns.Visitor;

public class TreasureChest : IGameObject
{
    public TreasureChest(int goldPieces)
    {
        GoldPieces = goldPieces;
    }

    public int GoldPieces { get; }

    public void Accept(IGameObjectVisitor visitor)
    {
        visitor.Visit(this);
    }
}
