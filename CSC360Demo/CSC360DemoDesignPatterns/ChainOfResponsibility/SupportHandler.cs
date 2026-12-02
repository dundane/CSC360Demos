namespace CSC360DemoDesignPatterns.ChainOfResponsibility;

public abstract class SupportHandler
{
    private SupportHandler? nextHandler;

    public SupportHandler SetNext(SupportHandler handler)
    {
        nextHandler = handler;
        return handler;
    }

    public void Handle(SupportTicket ticket)
    {
        if (CanHandle(ticket))
        {
            Resolve(ticket);
            return;
        }

        Console.WriteLine($"{HandlerName} can't resolve severity {ticket.Severity}; passing it along.");

        if (nextHandler is null)
        {
            Console.WriteLine($"No handler left. Ticket '{ticket.Description}' needs the game developers!");
            return;
        }

        nextHandler.Handle(ticket);
    }

    protected abstract string HandlerName { get; }
    protected abstract bool CanHandle(SupportTicket ticket);
    protected abstract void Resolve(SupportTicket ticket);
}
