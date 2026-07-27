using System;
using System.Collections.Generic;
using System.Text;
using G_Net_40_OOP06.Interfaces;

namespace G_Net_40_OOP06.Classes
{
    public partial class Cinema
    {
        public void PrintAllTickets()
        {
            Console.WriteLine("--- All Tickets (from Cinema.Reporting) ---");

            foreach (IPrintable item in tickets)
            {
                item.PrintInfo();
            }
        }

        public void ShowStatistics()
        {
            Console.WriteLine($"\n--- Statistics for {Name} ---");
            Console.WriteLine($"Total Tickets: {tickets.Count}");
            Console.WriteLine($"Total Revenue: {tickets.ToArray().GetTotalRevenue():F2}");
        }
    }
}
