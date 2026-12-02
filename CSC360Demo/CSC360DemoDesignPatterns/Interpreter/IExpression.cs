namespace CSC360DemoDesignPatterns.Interpreter;

public interface IExpression
{
    int Interpret(IReadOnlyDictionary<string, int> context);
}
