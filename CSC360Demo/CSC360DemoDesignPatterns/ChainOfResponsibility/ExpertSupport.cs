namespace CSC360DemoDesignPatterns.ChainOfResponsibility;

public class ExpertSupport : SupportHandler
{
    protected override string HandlerName => "Expert Support";

    protected override bool CanHandle(SupportTicket ticket)
    {
        return ticket.Severity == 2;
    }

    protected override void Resolve(SupportTicket ticket)
    {
        Console.WriteLine($"Expert Support patched '{ticket.Description}' with a carefully aimed keyboard shortcut.");
    }
}
