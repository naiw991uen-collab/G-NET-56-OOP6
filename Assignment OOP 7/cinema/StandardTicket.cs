namespace Assignment_OOP_7.cinema
{
    internal class StandardTicket : Ticket
    {
        public string SeatNumber { get; set; }

        public StandardTicket(string movieName, decimal price, string seatNumber) : base(movieName, price)
        {
            SeatNumber = seatNumber;
        }

        public override decimal GetFinalPrice()
        {
            return PriceAfterTax;
        }

        public override void Print()
        {
            string BookStatus = IsBooked ? "Yes" : "No";
            Console.WriteLine($" [Ticket #{TicketId}] {MovieName} | Standard  | Seat: {SeatNumber} | Price: {Price:G29} | Final: {GetFinalPrice():F2} | Booked: {BookStatus}");
        }
    }
}
