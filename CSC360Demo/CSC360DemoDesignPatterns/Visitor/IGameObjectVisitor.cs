namespace CSC360DemoDesignPatterns.Visitor;

public interface IGameObjectVisitor
{
    void Visit(Dragon dragon);
    void Visit(TreasureChest treasureChest);
}
