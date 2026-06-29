namespace Assignment_OOP_7.cinema.Interfaces
{
    internal interface IBookable
    {
        bool IsBooked { get; }
        void Book();
        void Cancel();
    }
}
