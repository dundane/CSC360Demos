namespace CSC360DemoDesignPatterns.Interpreter;

public class MultiplyExpression : IExpression
{
    private readonly IExpression left;
    private readonly IExpression right;

    public MultiplyExpression(IExpression left, IExpression right)
    {
        this.left = left;
        this.right = right;
    }

    public int Interpret(IReadOnlyDictionary<string, int> context)
    {
        return left.Interpret(context) * right.Interpret(context);
    }
}
