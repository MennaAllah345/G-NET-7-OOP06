using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_7_OOP06
{
    internal class StandardTicket : Ticket
    {
        public string Seat { get; set; }

        public StandardTicket(string movie, decimal price, string seat)
            : base(movie, price)
        {
            Seat = seat;
        }

        public override decimal CalculateFinalPrice()
        {
            return Price * 1.14m;
        }

        public override string TypeName() => "Standard";

        public override void Print()
        {
            Console.WriteLine(
                $"[Ticket #{TicketId}] {MovieName} | Standard | Seat: {Seat} | Price: {Price} | Final: {CalculateFinalPrice():F2} | Booked: {(IsBooked ? "Yes" : "No")}"
            );
        }
    }
}
