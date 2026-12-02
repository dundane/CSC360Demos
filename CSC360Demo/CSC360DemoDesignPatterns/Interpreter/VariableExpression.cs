namespace CSC360DemoDesignPatterns.Interpreter;

public class VariableExpression : IExpression
{
    public VariableExpression(string name)
    {
        Name = name;
    }

    public string Name { get; }

    public int Interpret(IReadOnlyDictionary<string, int> context)
    {
        return context[Name];
    }
}
