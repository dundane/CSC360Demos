namespace CSC360DemoDesignPatterns.Interpreter;

public class NumberExpression : IExpression
{
    public NumberExpression(int value)
    {
        Value = value;
    }

    public int Value { get; }

    public int Interpret(IReadOnlyDictionary<string, int> context)
    {
        return Value;
    }
}
