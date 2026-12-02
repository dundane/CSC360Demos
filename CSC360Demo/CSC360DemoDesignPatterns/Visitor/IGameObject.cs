namespace CSC360DemoDesignPatterns.Visitor;

public interface IGameObject
{
    void Accept(IGameObjectVisitor visitor);
}
