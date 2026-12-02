namespace CSC360DemoDesignPatterns.Memento;

public class SaveSlotCaretaker
{
    private readonly Stack<CharacterMemento> saveSlots = new();

    public void Save(AdventureHero hero)
    {
        saveSlots.Push(hero.CreateMemento());
        Console.WriteLine($"Saved game state. Save slots available: {saveSlots.Count}.");
    }

    public bool RestoreLatest(AdventureHero hero)
    {
        if (saveSlots.Count == 0)
        {
            Console.WriteLine("No save slots available.");
            return false;
        }

        hero.Restore(saveSlots.Pop());
        Console.WriteLine($"Loaded the latest save. Save slots remaining: {saveSlots.Count}.");
        return true;
    }
}
