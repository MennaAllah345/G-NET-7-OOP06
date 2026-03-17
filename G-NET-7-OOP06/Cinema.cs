using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_7_OOP06
{
    internal class Cinema
    {
        private List<Ticket> tickets = new List<Ticket>();

        public void Open()
        {
            Console.WriteLine("=== Cinema Opened ===");
            Console.WriteLine(" Projector ON\n");
        }

        public void Close()
        {
            Console.WriteLine("\n Projector OFF");
            Console.WriteLine("=== Cinema Closed ===");
        }

        public void AddTicket(Ticket t)
        {
            tickets.Add(t);
        }

        public void PrintAll()
        {
            Console.WriteLine(" --- All Tickets (from Cinema.Reporting) ---");
            foreach (var t in tickets)
            {
                t.Print();
            }
        }
    }
}
