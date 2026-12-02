namespace CSC360DemoDesignPatterns.Visitor;

public class Dragon : IGameObject
{
    public Dragon(string name, int threatLevel)
    {
        Name = name;
        ThreatLevel = threatLevel;
    }

    public string Name { get; }
    public int ThreatLevel { get; }

    public void Accept(IGameObjectVisitor visitor)
    {
        visitor.Visit(this);
    }
}
