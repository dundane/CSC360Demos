namespace CSC360DemoDesignPatterns.ChainOfResponsibility;

public class SupportTicket
{
    public SupportTicket(string description, int severity)
    {
        Description = description;
        Severity = severity;
    }

    public string Description { get; }
    public int Severity { get; }
}
