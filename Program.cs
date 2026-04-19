namespace BookStore_EF
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var dbContect = new Data.AppDbContext();
        }
    }
}
