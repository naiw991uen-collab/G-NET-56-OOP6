namespace Assignment_OOP_7.cinema
{
    internal partial class Cinema
    {
        private Projector projector;
        private Ticket[] tickets;
        private int TicketSize;
        public string CinemaName { get; set; }

        public Cinema(string cinemaName)
        {
            CinemaName = cinemaName;
            tickets = new Ticket[20];
            TicketSize = 0;
            projector = new Projector();
        }
        public void AddTicket(Ticket t)
        {
            if (TicketSize < 20)
            {
                tickets[TicketSize] = t;
                TicketSize++;
            }
            else
            {
                Console.WriteLine("Cinema is full! Cannot add more tickets");
            }
        }

        public void OpenCinema()
        {
            Console.WriteLine($"=== {CinemaName} Opened ==="); 
            projector.Start();
            Console.WriteLine();
        }
        public void CloseCinema()
        {
            projector.Stop();
            Console.WriteLine($"=== {CinemaName} Closed ===");
        }

    }
}
