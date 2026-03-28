using System.Buffers;

namespace Oop_Session_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cinema cin = new Cinema("Galaxy");

            cin.OpenCinema();

            Ticket ticket1 = new StandardTicket("Inception", 80, "A5");
            Ticket ticket2 = new VIPTicket("Avengers", 200, true);
            Ticket ticket3 = new IMAXTicket("Dune", 130, true);

            Console.WriteLine();
            Console.WriteLine("--- All Tickets (from Cinema.Reporting) ---");
            cin.AddTicket(ticket1);
            cin.AddTicket(ticket2);
            cin.AddTicket(ticket3);

            cin.PrintAllTickets();

            Console.WriteLine();
            Console.WriteLine("--- Polymorphism: Final Price per Ticket ---");
            Console.WriteLine("StandardTicket => Final Price: " + ticket1.CalculateFinalPrice());
            Console.WriteLine("VIPTicket => Final Price: " + ticket2.CalculateFinalPrice());
            Console.WriteLine("IMAXTicket => Final Price: " + ticket3.CalculateFinalPrice());
            Console.WriteLine();

            Console.WriteLine("--- Extension Method: Receipt ---");

            Console.WriteLine(ticket2.GenerateReciept());
            Console.WriteLine();

            Console.WriteLine("--- Extension Method: Total Revenue ---");

            Console.WriteLine(cin.Tickets.CalculateTotalRevenue());
            Console.WriteLine();
            Console.WriteLine();
            cin.CloseCinema();
        }
    }
}
