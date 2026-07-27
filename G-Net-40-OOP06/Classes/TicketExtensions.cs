using System;
using System.Collections.Generic;
using System.Text;

namespace G_Net_40_OOP06.Classes
{
    public static class TicketExtensions
    {
        // Extension 1: generate a formatted receipt from any ticket
        public static string GenerateReceipt(this Ticket ticket)
        {
            return
                "========== RECEIPT ==========\n" +
                $"  Movie    : {ticket.MovieName}\n" +
                $"  Type     : {ticket.TicketType()}\n" +
                $"  Price    : {ticket.Price}\n" +
                $"  Final    : {ticket.CalculateFinalPrice():F2}\n" +
                $"  Status   : {(ticket.IsBooked ? "Booked" : "Not Booked")}\n" +
                "=============================";
        }

        // Extension 2: total revenue from an array of tickets
        public static decimal GetTotalRevenue(this Ticket[] tickets)
        {
            return tickets.Sum(t => t.CalculateFinalPrice());
        }
    }
}
