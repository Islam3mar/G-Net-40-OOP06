using System;
using System.Collections.Generic;
using System.Text;

namespace G_Net_40_OOP06.Classes
{
    public class StandardTicket : Ticket
    {
        public string SeatNumber { get; set; }

        public StandardTicket(string movieName, decimal price, string seatNumber)
            : base(movieName, price)
        {
            SeatNumber = seatNumber;
        }

        public override string TicketType() => "Standard";

        public override decimal CalculateFinalPrice() => Price * 1.14m;

        public override void PrintInfo()
        {
            Console.WriteLine($"[Ticket #{TicketNumber}] {MovieName} | Standard | Seat: {SeatNumber} | Price: {Price} | Final: {CalculateFinalPrice():F2} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone() => new StandardTicket(MovieName, Price, SeatNumber);
    }
}
