using System.Net.Sockets;

namespace Oop_Session_6;

internal class StandardTicket : Ticket, IPrintable, IClonable
{
    private string _seatNumber = null!;

    public string SeatNumber
    {
        get { return _seatNumber; }
        set { _seatNumber = value; }
    }

    public StandardTicket(string movieName, decimal price, string seatNumber)
        : base(movieName, price)
    {
        this.SeatNumber = seatNumber;
    }

    public override string PrintTicket()
    {
        return base.PrintTicket() + $", Seat Number: {SeatNumber}";
    }

    public Ticket Clone()
    {
        var copy = new StandardTicket(this.MovieName, this.Price, this.SeatNumber);

        if (this.IsBooked)
        {
            copy.Book();
        }

        return copy;
    }

    public override decimal CalculateFinalPrice()
    {
        return PriceAfterTax;
    }
}
