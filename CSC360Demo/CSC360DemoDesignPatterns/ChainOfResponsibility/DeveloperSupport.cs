namespace CSC360DemoDesignPatterns.ChainOfResponsibility;

public class DeveloperSupport : SupportHandler
{
    protected override string HandlerName => "Developer Support";

    protected override bool CanHandle(SupportTicket ticket)
    {
        return ticket.Severity >= 3;
    }

    protected override void Resolve(SupportTicket ticket)
    {
        Console.WriteLine($"Developer Support took '{ticket.Description}' and is negotiating with the game engine.");
    }
}
