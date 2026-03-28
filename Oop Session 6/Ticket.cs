namespace Oop_Session_6;

public abstract class Ticket : IPrintable
{
    private string _movieName = null!;
    private decimal _price;
    private readonly int _ticketId;
    private static int _ticketCounter = 0;
    public bool IsBooked { get; private set; } = false;


    public string MovieName
    {
        get { return _movieName; }
        set { _movieName = value; }
    }

    public decimal Price
    {
        get { return _price; }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("Price cannot be negative.");
            }
            _price = value;
        }
    }

    public decimal PriceAfterTax
    {
        get { return _price * 1.14m; }
    }

    public int TicketId => _ticketId;


    public Ticket(string movieName, decimal price)
    {
        this.MovieName = movieName;
        this.Price = price;
        _ticketId = ++_ticketCounter;
    }

    public static int GetTotalTickets()
    {
        return _ticketCounter;
    }

    public void SetPrice(decimal price)
    {
        Price = price;
    }

    public void SetPrice(decimal basePrice, decimal multiplier)
    {
        Price = basePrice * multiplier;
    }

    public void Book()
    {
        if (IsBooked)
        {
            throw new InvalidOperationException("Ticket is already booked.");
        }
        IsBooked = true;
    }

    public void Cancel()
    {
        if (!IsBooked)
        {
            throw new InvalidOperationException("Ticket is not booked.");
        }
        IsBooked = false;
    }

    public virtual string PrintTicket()
    {
        string status = IsBooked ? "Booked" : "Available";
        return $"Ticket ID: {TicketId}, Movie Name: {MovieName}, Price: {Price}, Final Price: {CalculateFinalPrice():C}, Status: {status}";
    }

    public abstract decimal CalculateFinalPrice();
}
