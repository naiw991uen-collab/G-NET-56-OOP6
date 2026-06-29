namespace Assignment_OOP_7.cinema
{
    internal static class TicketExtensions
    {
        public static string GetReceipt(this Ticket ticket)
        {
            string bookStatus = ticket.IsBooked ? "Booked" : "Not Booked";
            return $" ========== RECEIPT ==========\n" +
                   $"   Movie    : {ticket.MovieName}\n " +
                   $"  Type     : {ticket.GetType().Name}\n" +
                   $"   Price   : {ticket.Price}\n" +
                   $"   Final   : {ticket.GetFinalPrice():F2}\n" +
                   $"   Status   : {bookStatus}\n" +
                   $" =============================";
        }

        public static decimal TotalRevenue(this Ticket[] tickets)
        {
            decimal total = 0;
            foreach (var ticketItem in tickets)
            {
                total += ticketItem.GetFinalPrice();
            }
            return total;
        }
    }
}
