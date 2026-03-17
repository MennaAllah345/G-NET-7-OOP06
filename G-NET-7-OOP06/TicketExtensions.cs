using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_7_OOP06
{
    internal static class TicketExtensions
    {
        public static string ToReceipt(this Ticket t)
        {
            return
    $@"========== RECEIPT ==========
  Movie    : {t.MovieName}
  Type     : {t.GetType().Name}
  Price    : {t.Price}
  Final    : {t.CalculateFinalPrice():F2}
  Status   : {(t.IsBooked ? "Booked" : "Not Booked")}
  =============================";
        }

        public static decimal TotalRevenue(this Ticket[] tickets)
        {
            return tickets.Sum(t => t.CalculateFinalPrice());
        }
    }
}
