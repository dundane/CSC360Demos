// See https://aka.ms/new-console-template for more information
using CSC360Demo;
using CSC360DemoDesignPatterns.AbstractFactory;
using CSC360DemoDesignPatterns.Adapter;
using CSC360DemoDesignPatterns.Bridge;
using CSC360DemoDesignPatterns.Builder;
using CSC360DemoDesignPatterns.ChainOfResponsibility;
using CSC360DemoDesignPatterns.Command;
using CSC360DemoDesignPatterns.CommandUndo;
using CSC360DemoDesignPatterns.Composite;
using CSC360DemoDesignPatterns.Decorator;
using CSC360DemoDesignPatterns.Facade;
using CSC360DemoDesignPatterns.Factory;
using CSC360DemoDesignPatterns.Flyweight;
using CSC360DemoDesignPatterns.Interpreter;
using CSC360DemoDesignPatterns.Iterator;
using CSC360DemoDesignPatterns.Mediator;
using CSC360DemoDesignPatterns.Memento;
using CSC360DemoDesignPatterns.Observer;
using CSC360DemoDesignPatterns.Prototype;
using CSC360DemoDesignPatterns.Proxy;
using CSC360DemoDesignPatterns.Singleton;
using CSC360DemoDesignPatterns.State;
using CSC360DemoDesignPatterns.Strategy;
using CSC360DemoDesignPatterns.TemplateMethod;
using CSC360DemoDesignPatterns.Visitor;
using System.Diagnostics;
using System.Management;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Unity;
using Unity.Lifetime;




internal class Program {
    private static void Main(string[] args) {
        RunDemoMenu(new (string Name, Action Run)[]
        {
            ("Abstract Factory", AbstractFactoryPatternDemo),
            ("Adapter", AdapterPatternDemo),
            ("Bridge", BridgePatternDemo),
            ("Builder", BuilderPatternDemo),
            ("Chain of Responsibility", ChainOfResponsibilityPatternDemo),
            ("Command (Controller)", CommandPatternDemo),
            ("Command (Undo/Redo)", CommandUndoRedoPatternDemo),
            ("Composite", CompositePatternDemo),
            ("Decorator", DecoratorPatternDemo),
            ("Flyweight", FlyweightPatternDemo),
            ("Interpreter", InterpreterPatternDemo),
            ("Iterator", IteratorPatternDemo),
            ("Mediator", MediatorPatternDemo),
            ("Memento", MementoPatternDemo),
            ("Observer", ObserverPatternDemo),
            ("Prototype", PrototypePatternDemo),
            ("Proxy", ProxyPatternDemo),
            ("State", StatePatternDemo),
            ("Strategy", StrategyPatternDemo),
            ("Template Method", TemplateMethodPatternDemo),
            ("Unity Dependency Injection", UnityDependencyInjectionDemo),
            ("Visitor", VisitorPatternDemo)
        });
    }

    private static void RunDemoMenu(IEnumerable<(string Name, Action Run)> demos)
    {
        (string Name, Action Run)[] sortedDemos = demos
            .OrderBy(demo => demo.Name, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        int selectedIndex = 0;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Design Pattern Demos");
            Console.WriteLine("Use the Up/Down arrow keys to select a demo, Enter to run, or Esc to exit.\n");

            for (int index = 0; index < sortedDemos.Length; index++)
            {
                if (index == selectedIndex)
                {
                    Console.BackgroundColor = ConsoleColor.DarkCyan;
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine($"> {sortedDemos[index].Name}");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"  {sortedDemos[index].Name}");
                }
            }

            ConsoleKey key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.UpArrow:
                    selectedIndex = (selectedIndex - 1 + sortedDemos.Length) % sortedDemos.Length;
                    break;
                case ConsoleKey.DownArrow:
                    selectedIndex = (selectedIndex + 1) % sortedDemos.Length;
                    break;
                case ConsoleKey.Enter:
                    Console.Clear();
                    sortedDemos[selectedIndex].Run();
                    Console.WriteLine("\nPress any key to return to the demo menu.");
                    Console.ReadKey(true);
                    break;
                case ConsoleKey.Escape:
                    return;
            }
        }
    }

    private static void CompositePatternDemo()
    {
        Console.WriteLine("\n=== Composite Pattern ===");
        RtsGame myRtsGame = new RtsGame();

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Attacking with Single Unit");
        myRtsGame.LeafAlone.Attack();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Attacking with Group Unit");
        myRtsGame.CompositeGroup.Attack();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Adding An Additonal Unit to Group Unit");
        myRtsGame.CompositeGroup.Add(new UnitLeaf());
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Attacking with Group Unit After Adding Another Unit");
        myRtsGame.CompositeGroup.Attack();

        IComposite secondComposit = new UnitGroup();
        IGameUnit secondCLeaf1 = new UnitLeaf() { UnitName = Guid.NewGuid().ToString() };
        IGameUnit secondCLeaf2 = new UnitLeaf() { UnitName = Guid.NewGuid().ToString() };

        secondComposit.Add(secondCLeaf1);
        secondComposit.Add(secondCLeaf2);
        myRtsGame.CompositeGroup.Add(secondComposit);

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Attacking with Group Unit After Adding Another Composit");
        myRtsGame.CompositeGroup.Attack();


        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Attacking with just the new group");
        secondComposit.Attack();

        Console.ResetColor();
    }

    private static void BuilderPatternDemo()
    {
        Console.WriteLine("\n=== Builder Pattern ===");
        Console.WriteLine("The Director chooses construction steps; the Builder assembles a Product.");
        GameCharacterDirector director = new();
        IGameCharacterBuilder builder = new ConcreteGameCharacterBuilder();

        Console.WriteLine("Director builds the knight configuration:");
        Console.WriteLine(director.BuildKnight(builder));

        Console.WriteLine("The same Builder interface creates a completely different rogue:");
        Console.WriteLine(director.BuildRogue(builder));
    }

    private static void PrototypePatternDemo()
    {
        Console.WriteLine("\n=== Prototype Pattern ===");
        Console.WriteLine("A Concrete Prototype is cloned, then each clone is customized independently.");
        DungeonHero prototype = new("Template Hero", "Adventurer", new[] { "Map", "Wooden Sword" });
        DungeonHero mage = prototype.Clone();
        mage.Name = "Mira";
        mage.ClassName = "Mage";
        mage.AddEquipment("Extremely Large Spellbook");

        DungeonHero chef = prototype.Clone();
        chef.Name = "Chef Knives";
        chef.ClassName = "Culinary Knight";
        chef.AddEquipment("Enchanted Frying Pan");

        Console.WriteLine($"Prototype: {prototype}");
        Console.WriteLine($"First clone: {mage}");
        Console.WriteLine($"Second clone: {chef}");
        Console.WriteLine("The prototype's equipment stayed unchanged, so the clones do not share their mutable list.");
    }

    private static void ChainOfResponsibilityPatternDemo()
    {
        Console.WriteLine("\n=== Chain of Responsibility Pattern ===");
        Console.WriteLine("Each handler either resolves a ticket or passes it to its successor.");
        Console.WriteLine("Chain order: Apprentice Support -> Expert Support -> Developer Support.");
        SupportHandler apprentice = new ApprenticeSupport();
        apprentice.SetNext(new ExpertSupport()).SetNext(new DeveloperSupport());

        SupportTicket[] tickets =
        {
            new("The hero is stuck doing the chicken dance", 1),
            new("Inventory sorts socks before swords", 2),
            new("The final boss has become a friendly toaster", 4)
        };

        foreach (SupportTicket ticket in tickets)
        {
            Console.WriteLine($"\nNew ticket (severity {ticket.Severity}): {ticket.Description}");
            apprentice.Handle(ticket);
        }
    }

    private static void InterpreterPatternDemo()
    {
        Console.WriteLine("\n=== Interpreter Pattern ===");
        Console.WriteLine("Terminal expressions read numbers and variables; nonterminal expressions combine them.");
        IReadOnlyDictionary<string, int> context = new Dictionary<string, int>
        {
            ["BASE_SCORE"] = 120,
            ["BONUS"] = 30,
            ["MULTIPLIER"] = 2
        };

        IExpression expression = new MultiplyExpression(
            new AddExpression(new VariableExpression("BASE_SCORE"), new VariableExpression("BONUS")),
            new VariableExpression("MULTIPLIER"));

        Console.WriteLine("Expression tree: (BASE_SCORE + BONUS) * MULTIPLIER");
        Console.WriteLine($"Context: BASE_SCORE={context["BASE_SCORE"]}, BONUS={context["BONUS"]}, MULTIPLIER={context["MULTIPLIER"]}");
        Console.WriteLine($"Interpreted score: {expression.Interpret(context)}");
    }

    private static void MementoPatternDemo()
    {
        Console.WriteLine("\n=== Memento Pattern ===");
        Console.WriteLine("The Originator creates a Memento; the Caretaker stores it without changing its contents.");
        AdventureHero hero = new("Pixel the Brave", 100, "Sunny Village", new[] { "Wooden Shield" });
        SaveSlotCaretaker saveSlots = new();

        Console.WriteLine($"Before saving: {hero}");
        saveSlots.Save(hero);
        Console.WriteLine("Pixel explores the volcano, takes a lava bath, and finds a suspiciously warm gem.");
        hero.TravelTo("Definitely-Not-Hot Volcano");
        hero.TakeDamage(85);
        hero.AddItem("Suspiciously Warm Gem");
        Console.WriteLine($"After the adventure: {hero}");

        Console.WriteLine("The player chooses Load Game:");
        saveSlots.RestoreLatest(hero);
        Console.WriteLine($"Restored hero: {hero}");
    }

    private static void TemplateMethodPatternDemo()
    {
        Console.WriteLine("\n=== Template Method Pattern ===");
        Console.WriteLine("GameLevel fixes the algorithm order; subclasses provide the level-specific steps.");
        GameLevel[] levels = { new HauntedMansionLevel(), new SpaceStationLevel() };

        foreach (GameLevel level in levels)
        {
            level.PlayLevel();
        }
    }

    private static void VisitorPatternDemo()
    {
        Console.WriteLine("\n=== Visitor Pattern ===");
        Console.WriteLine("Game objects accept visitors, allowing new operations without adding them to each object.");
        List<IGameObject> dungeon = new()
        {
            new Dragon("Sir Scales-a-Lot", 3),
            new TreasureChest(250),
            new Dragon("The Nap-Seeking Wyrm", 5),
            new TreasureChest(75)
        };

        ScoreVisitor scoreVisitor = new();
        Console.WriteLine("The ScoreVisitor evaluates each object:");
        foreach (IGameObject gameObject in dungeon)
        {
            gameObject.Accept(scoreVisitor);
        }
        Console.WriteLine($"Final score: {scoreVisitor.Score}");

        Console.WriteLine("A different visitor can perform a different operation on the same objects:");
        CommentaryVisitor commentaryVisitor = new();
        foreach (IGameObject gameObject in dungeon)
        {
            gameObject.Accept(commentaryVisitor);
        }
    }

    private static void CommandPatternDemo()
    {
        Console.WriteLine("\n=== Command Pattern ===");
        ICharacter character = new CharacterReceiver();
        XboxControllerInvoker controller = new();
        controller.SetCommand("B", new JumpCommand(character));
        controller.SetCommand("A", new AttackCommand(character));
        controller.SetCommand("X", new DashCommand(character));
        controller.SetCommand("Y", new CrouchCommand(character));

        Console.WriteLine("Press A, B, X, or Y to issue a command; press Q to quit.");
        while (true)
        {
            string pressedKey = Console.ReadKey(true).Key.ToString().ToUpperInvariant();
            Console.WriteLine($"Controller button {pressedKey} pressed.");
            if (pressedKey == "Q")
            {
                break;
            }

            controller.PressButton(pressedKey);
        }
    }

    private static void CommandUndoRedoPatternDemo()
    {
        Console.WriteLine("\n=== Command Pattern: Undo and Redo ===");
        Console.WriteLine("The Invoker stores commands; each command can restore the Receiver's prior state.");
        AdventureCharacter character = new();
        CommandHistory history = new();

        Console.WriteLine($"Starting state: {character}");
        Console.WriteLine("Execute: move east three tiles.");
        history.Execute(new MoveCharacterCommand(character, 3, 0));
        Console.WriteLine($"Current state: {character}");

        Console.WriteLine("Execute: turn north.");
        history.Execute(new TurnCharacterCommand(character, "North"));
        Console.WriteLine($"Current state: {character}");

        Console.WriteLine("Execute: move north two tiles.");
        history.Execute(new MoveCharacterCommand(character, 0, 2));
        Console.WriteLine($"Current state: {character}");

        Console.WriteLine("Undo the northward movement:");
        history.Undo();
        Console.WriteLine($"Current state: {character}");

        Console.WriteLine("Redo the northward movement:");
        history.Redo();
        Console.WriteLine($"Current state: {character}");

        Console.WriteLine("Undo twice to return to the state before turning north:");
        history.Undo();
        history.Undo();
        Console.WriteLine($"Current state: {character}");

        Console.WriteLine("Execute a new command after undo: move west one tile.");
        history.Execute(new MoveCharacterCommand(character, -1, 0));
        Console.WriteLine($"Current state: {character}");
        Console.WriteLine(history.CanRedo
            ? "A redo command is available."
            : "Redo history was cleared by the new command, as expected.");
    }

    private static void MediatorPatternDemo()
    {
        Console.WriteLine("\n=== Mediator Pattern ===");
        IChatMediator mediator = new ConcreteMediator();
        IColleague alice = new ConcreteColleague(mediator, "Alice");
        IColleague bob = new ConcreteColleague(mediator, "Bob");
        IColleague charlie = new ConcreteColleague(mediator, "Charlie");

        Console.WriteLine("Alice sends a message through the mediator:");
        alice.Send("Hello, team!");
        Console.WriteLine("Bob replies through the same mediator:");
        bob.Send("Hi Alice!");
        Console.WriteLine("Charlie joins the conversation:");
        charlie.Send("I brought snacks!");
    }

    private static void DecoratorPatternDemo()
    {
        Console.WriteLine("\n=== Decorator Pattern ===");
        IText text = new PlainText();
        Console.WriteLine($"Plain component: {text.Render()}");

        text = new BoldDecorator(text);
        Console.WriteLine($"After adding the BoldDecorator: {text.Render()}");

        text = new ItalicDecorator(text);
        Console.WriteLine($"After wrapping it with the ItalicDecorator: {text.Render()}");
    }

    private static void ProxyPatternDemo()
    {
        Console.WriteLine("\n=== Proxy Pattern ===");
        Console.WriteLine("The proxy returns cached data when the real source has not changed.");
        IDataSource dataSource = new ProxySource(new ActualSource());

        for (int requestNumber = 1; requestNumber <= 5; requestNumber++)
        {
            Console.WriteLine($"Request {requestNumber}: {dataSource.SomeVeryExpensiveDataActivity()}");
        }
    }

    private static void FlyweightPatternDemo()
    {
        Console.WriteLine("\n=== Flyweight Pattern ===");
        Console.WriteLine("Each CombatUnit keeps its own name while soldier type data is shared by the factory.");
        List<CombatUnit> units = new();
        FlyweightFactory factory = new();
        units.Add(new CombatUnit("Chuck the Sniper", factory.GetFlyweightSoliderType("Sniper")));
        units.Add(new CombatUnit("Jim the Infantry", factory.GetFlyweightSoliderType("Infantry")));
        units.Add(new CombatUnit("Bob the Infantry", factory.GetFlyweightSoliderType("Infantry")));

        PrintCombatUnits(units);
        Console.WriteLine("Upgrading the shared Infantry flyweight:");
        factory.GetFlyweightSoliderType("Infantry").OffensiveStrength++;
        factory.GetFlyweightSoliderType("Infantry").DefensiveStrength++;
        PrintCombatUnits(units);
    }

    private static void PrintCombatUnits(IEnumerable<CombatUnit> units)
    {
        foreach (CombatUnit unit in units)
        {
            Console.WriteLine($"{unit.Name}: offensive strength {unit.SoldierTypeCommon.OffensiveStrength}, defensive strength {unit.SoldierTypeCommon.DefensiveStrength}");
        }
    }

    private static void IteratorPatternDemo()
    {
        Console.WriteLine("\n=== Iterator Pattern ===");
        ConcreteCollection<int> collection = new(new[] { 1, 2, 3, 4, 5 });
        IIterator<int> iterator = collection.CreateIterator();

        Console.WriteLine("Traverse the collection through its custom Iterator:");
        while (iterator.MoveNext())
        {
            Console.WriteLine(iterator.Current);
        }

        Console.WriteLine("A standard foreach can provide the same traversal for a List:");
        List<int> values = new() { 1, 2, 3, 4, 5 };
        foreach (int value in values.Where(value => value % 2 == 0))
        {
            Console.WriteLine($"Even value: {value}");
        }
    }

    private static void ObserverPatternDemo()
    {
        Console.WriteLine("\n=== Observer Pattern ===");
        IPublisher publisher = new ConcretePublisher();
        ISubscriber observerOne = new ConcreteObserverOne();
        ISubscriber observerTwo = new ConcreteObserverTwo();
        ISubscriber observerThree = new ConcreteObserverThree();

        publisher.RegisterSubscriber(observerOne);
        publisher.RegisterSubscriber(observerTwo);
        publisher.RegisterSubscriber(observerThree);
        Console.WriteLine("Three observers are registered. Enter updates; type EXIT to stop.");

        while (true)
        {
            Console.Write("New publisher state: ");
            string? newState = Console.ReadLine();
            if (newState is null || newState.Equals("EXIT", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            publisher.Publish(newState);
        }

        Console.WriteLine("Unregistering Observer One and publishing one final update:");
        publisher.UnregisterSubscriber(observerOne);
        publisher.Publish("PublishAll");
    }

    private static void BridgePatternDemo()
    {
        Console.WriteLine("\n=== Bridge Pattern ===");
        IShape circle = new Circle(new MagentaColor());
        IShape square = new Square(new GreenColor());

        Console.WriteLine("A Circle delegates its color operation to MagentaColor:");
        circle.Draw();
        Console.WriteLine("A Square delegates its color operation to GreenColor:");
        square.Draw();
    }

    private static void StrategyPatternDemo()
    {
        Console.WriteLine("\n=== Strategy Pattern ===");
        IAIOpponent blueOpponent = new AIOpponent(new DefensiveStrategy());
        Console.WriteLine("Blue Team attacks with the Defensive strategy:");
        blueOpponent.Attack();

        Console.WriteLine("Switching the strategy at runtime to Balanced:");
        blueOpponent.SetStrategy(new BalancedStrategy());
        blueOpponent.Attack();

        Console.WriteLine("Switching the strategy at runtime to Aggressive:");
        blueOpponent.SetStrategy(new AgressiveStrategy());
        blueOpponent.Attack();
    }

    private static void AdapterPatternDemo()
    {
        Console.WriteLine("\n=== Adapter Pattern ===");
        IRoundPeg roundPeg = new RoundPeg(3);
        ISquarePeg squarePeg = new SquarePeg(2);
        IRoundPeg adaptedSquarePeg = new SquarePegAdapter(squarePeg);

        Console.WriteLine($"The round peg's radius is {roundPeg.GetRadius()}.");
        Console.WriteLine($"The square peg's width is {squarePeg.GetWidth()}.");
        Console.WriteLine($"The adapter lets the square peg fit a round hole with radius {adaptedSquarePeg.GetRadius():F2}.");
    }

    private static void StatePatternDemo()
    {
        Console.WriteLine("\n=== State Pattern ===");
        Console.WriteLine("The Context delegates playback to its current State; changing State changes the behavior.");
        IBoomBoxSource[] sources =
        {
            new Cassette(),
            new Player45(),
            new CassetteTwo(),
            new AMRadio(),
            new FMRadio(),
            new CD(),
            new MP3Player(),
            new EightTrack()
        };

        Context context = new(sources[0]);
        foreach (IBoomBoxSource source in sources)
        {
            context.SetContext(source);
            Console.WriteLine(context.PlayMusic());
        }
    }

    private static void AbstractFactoryPatternDemo()
    {
        Console.WriteLine("\n=== Abstract Factory Pattern ===");
        AnimalFactoryAbstract factoryProvider = new();
        IAnimalFactory petFactory = factoryProvider.GetFactory("pet");
        IAnimalFactory wildFactory = factoryProvider.GetFactory("wild");

        Console.WriteLine("The Pet factory creates a family of pet animals:");
        Console.WriteLine(petFactory.CreateAnimal("dog").Speak());
        Console.WriteLine(petFactory.CreateAnimal("cat").Speak());
        Console.WriteLine("The Wild factory creates the corresponding wild family:");
        Console.WriteLine(wildFactory.CreateAnimal("dog").Speak());
        Console.WriteLine(wildFactory.CreateAnimal("cat").Speak());
    }

    private static void UnityDependencyInjectionDemo()
    {
        Console.WriteLine("\n=== Unity Dependency Injection Demo ===");
        IUnityContainer container = new UnityContainer();
        container.RegisterType<ISingletonForIoc, SingletonForIoc>(new ContainerControlledLifetimeManager());
        container.RegisterType<IProgramShell, SingletonProgramShell>(new TransientLifetimeManager());

        Console.WriteLine("Resolving a program shell and its singleton dependency:");
        IProgramShell firstShell = container.Resolve<IProgramShell>();
        ISingletonForIoc singleton = container.Resolve<ISingletonForIoc>();
        Console.WriteLine($"First shell identity: {firstShell.ShellIdentity}");
        Console.WriteLine($"Singleton identity from the shell: {firstShell.InvokeTest()}");
        Console.WriteLine($"Singleton identity resolved directly: {singleton.InstanceGuid}");

        IProgramShell secondShell = container.Resolve<IProgramShell>();
        Console.WriteLine($"Second shell identity: {secondShell.ShellIdentity}");
        Console.WriteLine($"Singleton identity from the second shell: {secondShell.InvokeTest()}");
    }

    public static void KillSpotify() {
        // Create a query to find the Spotify process
        string query = "SELECT * FROM Win32_Process WHERE Name='Spotify.exe'";
        ManagementObjectSearcher searcher = new ManagementObjectSearcher(query);

        // Execute the query and close each process
        foreach (ManagementObject obj in searcher.Get()) {
            uint processId = (uint)obj["ProcessId"];
            Process process = Process.GetProcessById((int)processId);
            process.Kill();
        }
        Thread.Sleep(2000);
    }

}
