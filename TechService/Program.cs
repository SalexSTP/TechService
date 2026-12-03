using TechService.Data;

namespace TechService
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TechServiceDbContext context = new TechServiceDbContext();

            TechServiceSeed.SeedData(context);
        }
    }
}
