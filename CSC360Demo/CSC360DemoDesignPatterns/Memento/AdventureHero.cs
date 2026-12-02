namespace CSC360DemoDesignPatterns.Memento;

public class AdventureHero
{
    private readonly List<string> inventory;

    public AdventureHero(string name, int health, string location, IEnumerable<string> inventory)
    {
        Name = name;
        Health = health;
        Location = location;
        this.inventory = new List<string>(inventory);
    }

    public string Name { get; private set; }
    public int Health { get; private set; }
    public string Location { get; private set; }

    public void TakeDamage(int amount)
    {
        Health = Math.Max(0, Health - amount);
    }

    public void TravelTo(string location)
    {
        Location = location;
    }

    public void AddItem(string item)
    {
        inventory.Add(item);
    }

    public CharacterMemento CreateMemento()
    {
        return new CharacterMemento(Name, Health, Location, inventory);
    }

    public void Restore(CharacterMemento memento)
    {
        Name = memento.Name;
        Health = memento.Health;
        Location = memento.Location;
        inventory.Clear();
        inventory.AddRange(memento.Inventory);
    }

    public override string ToString()
    {
        return $"{Name}: health={Health}, location={Location}, inventory=[{string.Join(", ", inventory)}]";
    }
}
