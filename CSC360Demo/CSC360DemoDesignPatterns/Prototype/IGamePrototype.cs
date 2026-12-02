namespace CSC360DemoDesignPatterns.Prototype;

public interface IGamePrototype<T>
{
    T Clone();
}
