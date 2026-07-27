using System;
using System.Collections.Generic;
using System.Text;

namespace G_Net_40_OOP06.Classes
{
    public class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public decimal VipFee { get; set; } = 50m;

        public VIPTicket(string movieName, decimal price, bool loungeAccess)
            : base(movieName, price)
        {
            LoungeAccess = loungeAccess;
        }

        public override string TicketType() => "VIP";

        public override decimal CalculateFinalPrice() => Price * 1.14m;

        public override void PrintInfo()
        {
            Console.WriteLine($"[Ticket #{TicketNumber}] {MovieName} | VIP | Lounge: {(LoungeAccess ? "Yes" : "No")} | Fee: {VipFee} | Price: {Price} | Final: {CalculateFinalPrice():F2} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone() => new VIPTicket(MovieName, Price, LoungeAccess) { VipFee = this.VipFee };
    }
}
