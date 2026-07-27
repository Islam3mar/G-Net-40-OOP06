using System;
using System.Collections.Generic;
using System.Text;

namespace G_Net_40_OOP06.Classes
{
    public partial class Cinema
    {
        public string Name { get; set; }
        public Projector Projector { get; set; }

        private readonly List<Ticket> tickets = new();

        public Cinema(string name, Projector projector)
        {
            Name = name;
            Projector = projector;
        }

        public void OpenCinema()
        {
            System.Console.WriteLine("=== Cinema Opened ===\n");
        }

        public void CloseCinema()
        {
            System.Console.WriteLine("\n=== Cinema Closed ===");
        }

        public void AddTicket(Ticket ticket)
        {
            tickets.Add(ticket);
        }
    }
}
