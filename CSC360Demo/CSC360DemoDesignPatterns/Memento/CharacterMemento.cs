namespace CSC360DemoDesignPatterns.Memento;

public class CharacterMemento
{
    public CharacterMemento(string name, int health, string location, IEnumerable<string> inventory)
    {
        Name = name;
        Health = health;
        Location = location;
        Inventory = inventory.ToArray();
    }

    public string Name { get; }
    public int Health { get; }
    public string Location { get; }
    public IReadOnlyList<string> Inventory { get; }
}
