using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_7_OOP06
{
    internal abstract class Ticket
    {
        private static int counter = 1;

        public int TicketId { get; private set; }
        public string MovieName { get; set; }
        public decimal Price { get; set; }
        public bool IsBooked { get; private set; }

        protected Ticket(string movie, decimal price)
        {
            TicketId = counter++;
            MovieName = movie;
            Price = price;
        }

        public abstract decimal CalculateFinalPrice();

        public virtual string TypeName() => "Ticket";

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

        public virtual void Print()
        {
            Console.WriteLine(
                $"[Ticket #{TicketId}] {MovieName} | {TypeName()} | Price: {Price} | Final: {CalculateFinalPrice():F2} | Booked: {(IsBooked ? "Yes" : "No")}"
            );
        }
    }
}
