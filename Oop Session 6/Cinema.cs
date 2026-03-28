using System.Buffers;

namespace Oop_Session_6;

internal partial class Cinema
{
    private string _name = null!;
    private readonly Projector projector;

    private IPrintable[] _tickets = new IPrintable[20];

    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }

    public Ticket[] Tickets => _tickets.OfType<Ticket>().ToArray();

    public Cinema(string name)
    {
        this.Name = name;
        projector = new Projector();
        projector.TurnOn();
    }

    public void AddTicket(IPrintable t)
    {
        for (int i = 0; i < _tickets.Length; i++)
        {
            if (_tickets[i] == null)
            {
                _tickets[i] = t;
                return;
            }
        }

        throw new InvalidOperationException("No more seats available.");
    }

    public void OpenCinema()
    {
        projector.TurnOn();
        Console.WriteLine("=== Cinema is Opened ===");
    }

    public void CloseCinema()
    {
        projector.TurnOff();
        Console.WriteLine("=== Cinema is Closed ===");
    }
}
