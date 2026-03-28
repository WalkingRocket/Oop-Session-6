namespace Oop_Session_6;

public static class TicketExtentions
{
    public static string GenerateReciept(this Ticket ticket)
    {
        return $"========== RECEIPT ==========\r\n" +
              $"  Movie    : {ticket.MovieName}\n" +
              $"  Type     : {ticket.GetType().Name}\n" +
              $"  Price    : {ticket.Price}\n" +
              $"  Final    : {ticket.CalculateFinalPrice()}\n" +
              $"  Status   : {ticket.IsBooked}\n" +
              "=============================";
    }

    public static decimal CalculateTotalRevenue(this Ticket[] tickets)
    {
        decimal total = 0;
        foreach (var ticket in tickets)
        {
            if (ticket != null)
            {
                total += ticket.CalculateFinalPrice();
            }
        }

        return total;
    }
}
