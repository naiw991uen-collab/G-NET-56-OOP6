using Assignment_OOP_7.cinema.Interfaces;

namespace Assignment_OOP_7.cinema
{
    internal partial class Cinema
    {
        public void PrintAllTickets()
        {
            Console.WriteLine(" --- All Tickets (from Cinema.Reporting) ---");

            for (int i = 0; i < TicketSize; i++)
            {
               tickets[i].Print();
            }
        }
    }
}
