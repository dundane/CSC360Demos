namespace CSC360DemoDesignPatterns.Prototype;

public class DungeonHero : IGamePrototype<DungeonHero>
{
    private readonly List<string> equipment;

    public DungeonHero(string name, string className, IEnumerable<string> equipment)
    {
        Name = name;
        ClassName = className;
        this.equipment = new List<string>(equipment);
    }

    private DungeonHero(DungeonHero prototype)
    {
        Name = prototype.Name;
        ClassName = prototype.ClassName;
        equipment = new List<string>(prototype.equipment);
    }

    public string Name { get; set; }
    public string ClassName { get; set; }

    public void AddEquipment(string item)
    {
        equipment.Add(item);
    }

    public DungeonHero Clone()
    {
        return new DungeonHero(this);
    }

    public override string ToString()
    {
        return $"{Name} the {ClassName} carries: {string.Join(", ", equipment)}";
    }
}
