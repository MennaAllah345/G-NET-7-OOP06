using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_7_OOP06
{
    internal class VIPTicket : Ticket
    {
        public bool Lounge { get; set; }
        public decimal Fee { get; set; }

        public VIPTicket(string movie, decimal price, bool lounge, decimal fee)
            : base(movie, price)
        {
            Lounge = lounge;
            Fee = fee;
        }

        public override decimal CalculateFinalPrice()
        {
            return (Price + Fee) * 1.14m;
        }

        public override string TypeName() => "VIP";

        public override void Print()
        {
            Console.WriteLine(
                $"[Ticket #{TicketId}] {MovieName} | VIP | Lounge: {Lounge} | Fee: {Fee} | Price: {Price} | Final: {CalculateFinalPrice():F2} | Booked: {(IsBooked ? "Yes" : "No")}"
            );
        }
    }
}
