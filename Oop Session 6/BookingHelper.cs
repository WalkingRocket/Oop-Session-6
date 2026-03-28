namespace Oop_Session_6;

public static class BookingHelper
{
    private static int _bookingCounter = 0;

    public static decimal CalcGroupDiscount(int numberOfTickets, decimal pricePerTicket)
    {
        decimal total = numberOfTickets * pricePerTicket;
        if (numberOfTickets >= 5)
        {
            total *= 0.9m;
        }
        return total;
    }

    public static string GenerateBookingReference()
    {
        _bookingCounter++;
        return $"BK-{_bookingCounter}";
    }

    public static void PrintAll(IPrintable[] objects)
    {
        foreach (var obj in objects)
        {
            if (obj != null)
            {
                Console.WriteLine(obj.PrintTicket());
            }
        }
    }
}
