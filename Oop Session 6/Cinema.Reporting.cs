namespace Oop_Session_6;

internal partial class Cinema
{
    public void PrintAllTickets()
    {
        foreach (var t in _tickets)
        {
            if (t != null)
            {
                Console.WriteLine(t.PrintTicket());
            }
        }
    }

    public static void ProcessTicket(IPrintable t)
    {
        Console.WriteLine(t.PrintTicket());
    }
}
