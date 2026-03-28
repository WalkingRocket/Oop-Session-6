using System.Diagnostics;
using System.Net.Sockets;

namespace Oop_Session_6;

internal class IMAXTicket : Ticket, IClonable
{
    private bool Is3D;
    public bool Is3D1
    {
        get { return Is3D; }
        set { Is3D = value; }
    }

    public IMAXTicket(string movieName, decimal price, bool is3D)
        : base(movieName, price)
    {
        this.Is3D1 = is3D;
    }

    public override string PrintTicket()
    {
        return base.PrintTicket() + $", Is 3D: {Is3D1}";
    }

    public Ticket Clone()
    {
        var copy = new IMAXTicket(this.MovieName, this.Price, this.Is3D1);

        if (this.IsBooked)
        {
            copy.Book();
        }

        return copy;
    }

    public override decimal CalculateFinalPrice()
    {
        return Is3D1 ? PriceAfterTax + 30m : PriceAfterTax;
    }
}