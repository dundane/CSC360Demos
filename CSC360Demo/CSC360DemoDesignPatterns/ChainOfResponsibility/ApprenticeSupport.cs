namespace CSC360DemoDesignPatterns.ChainOfResponsibility;

public class ApprenticeSupport : SupportHandler
{
    protected override string HandlerName => "Apprentice Support";

    protected override bool CanHandle(SupportTicket ticket)
    {
        return ticket.Severity == 1;
    }

    protected override void Resolve(SupportTicket ticket)
    {
        Console.WriteLine($"Apprentice Support fixed '{ticket.Description}' with the ancient art of restarting the game.");
    }
}
