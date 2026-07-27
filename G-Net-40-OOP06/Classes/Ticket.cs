using System;
using System.Buffers;
using System.Collections.Generic;
using System.Text;
using G_Net_40_OOP06.Interfaces;

namespace G_Net_40_OOP06.Classes
{
    public abstract class Ticket : IPrintable, IBookable, ICloneable
    {
        private static int counter = 1;

        public int TicketNumber { get; private set; }
        public string MovieName { get; set; }
        public decimal Price { get; protected set; }
        public bool IsBooked { get; private set; }

        protected Ticket(string movieName, decimal price)
        {
            TicketNumber = counter++;
            MovieName = movieName;
            Price = price;
            IsBooked = false;
        }

        // Abstract: every ticket type MUST calculate its own final price
        public abstract decimal CalculateFinalPrice();

        // Virtual: has a default, but a type can override if needed
        public virtual string TicketType() => "General";

        // Concrete: shared by all types, no need to override
        public bool Book()
        {
            if (IsBooked) return false;
            IsBooked = true;
            return true;
        }

        public bool Cancel()
        {
            if (!IsBooked) return false;
            IsBooked = false;
            return true;
        }

        public decimal SetPrice(decimal price)
        {
            Price = price;
            return Price;
        }

        public decimal SetPrice(decimal price, decimal multiplier)
        {
            Price = price * multiplier;
            return Price;
        }

        public abstract void PrintInfo();
        public abstract object Clone();
    }
}
