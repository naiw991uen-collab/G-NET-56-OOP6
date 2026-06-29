using Assignment_OOP_7.cinema.Interfaces;

namespace Assignment_OOP_7.cinema
{
    internal abstract class Ticket : IPrintable ,  IBookable
    {
        public string MovieName { get; set; }
        public int TicketId { get; private set; }
        private decimal price;
        private static int TotalCount = 0;
        public bool IsBooked { get; private set; } = false;
        public virtual void Print()
        {
            Console.Write($"[Ticket #{TicketId}] {MovieName} | Price: {price:G29} EGP | After Tax: {PriceAfterTax:F2} EGP");
        }

        public void Book()
        {
            if (IsBooked)
                throw new InvalidOperationException($"Ticket #{TicketId} is already booked");
            IsBooked = true;
        }

        public void Cancel()
        {
            if (!IsBooked)
                throw new InvalidOperationException($"Ticket #{TicketId} is not booked");
            IsBooked = false;
        }


        public decimal Price
        {
            get
            {
                return price;
            }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Price must be greater than 0");
                }
                price = value;
            }

        }

        public decimal PriceAfterTax
        {
            get { return price * 1.14m; }
        }

        public Ticket(string movieName, decimal price)
        {
            MovieName = movieName;
            Price = price;
            TotalCount++;
            TicketId = TotalCount;
            IsBooked = false;
        }

        public static int GetTotalTickets() => TotalCount;


        public void SetPrice(decimal NewPrice) => Price = NewPrice;

        public abstract decimal GetFinalPrice();

        public void SetPrice(decimal BasePrice, decimal MultiblePrice) => Price = BasePrice * MultiblePrice;
    }
}
