using System;
using System.Collections.Generic;
using System.Text;

namespace G_Net_40_OOP06.Classes
{
    public class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movieName, decimal price, bool is3D)
            : base(movieName, price)
        {
            Is3D = is3D;
        }

        public override string TicketType() => "IMAX";

        public override decimal CalculateFinalPrice() => Price * 1.14m;

        public override void PrintInfo()
        {
            Console.WriteLine($"[Ticket #{TicketNumber}] {MovieName} | IMAX | 3D: {(Is3D ? "Yes" : "No")} | Price: {Price} | Final: {CalculateFinalPrice():F2} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone() => new IMAXTicket(MovieName, Price, Is3D);
    }
}
