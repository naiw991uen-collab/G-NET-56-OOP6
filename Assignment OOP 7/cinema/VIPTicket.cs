namespace Assignment_OOP_7.cinema
{
    internal class VIPTicket : Ticket , ICloneable
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; set; } = 50m;

        public VIPTicket(string movieName, decimal price, bool loungeAccess) : base(movieName, price)
        {
            LoungeAccess = loungeAccess;
        }

        public object Clone()
        {
            VIPTicket vIPTicket = new VIPTicket(this.MovieName, this.Price, this.LoungeAccess);
            vIPTicket.ServiceFee = this.ServiceFee;
            return vIPTicket;
        }

        public override void Print()
        {
            string longStatus = LoungeAccess ? "Yes" : "No";
            string BookStatus = IsBooked ? "Yes" : "No";
            Console.WriteLine($" [Ticket #{TicketId}] {MovieName} | VIP | Lounge: {longStatus} | Fee: {ServiceFee} | Price: {Price} | Final: {GetFinalPrice():F2} | Booked: {BookStatus}");
        }

        public override decimal GetFinalPrice()
        {
            return (Price + ServiceFee) * 1.14m;
        }
    }
}
