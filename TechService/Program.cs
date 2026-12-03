using Microsoft.EntityFrameworkCore;
using TechService.Data;
using TechService.Models;

namespace TechService
{
    public class Program
    {
        static void Main(string[] args)
        {
            TechServiceDbContext context = new TechServiceDbContext();

            //TechServiceSeed.SeedData(context);

            //ReturnAllCustomersAndDevices(context);

            ReturnOngoingRapairOrders(context);

            //ReturnRepairHistory(context);

        }

        static void ReturnAllCustomersAndDevices(TechServiceDbContext context)
        {
            var customers = context.Customers
                .Select(c => new { c.Id, c.Name, c.Devices })
                .ToList();

            foreach (var customer in customers)
            {
                Console.WriteLine($"Customer ID: {customer.Id}, Name: {customer.Name}");

                foreach (var device in customer.Devices)
                {
                    Console.WriteLine($" - Device: {device.Brand} {device.Model}");
                }
            }
        }

        static void ReturnOngoingRapairOrders(TechServiceDbContext context)
        {
            var orders = context.RepairOrders
                .Where(o => o.IsCompleted == false)
                .Select(o => new { o.Device.Customer.Name, o.Device.Brand, o.Device.Model, o.ReportedProblem, o.CreatedOn, TotalPrice = o.RepairTasks.Sum(rt => rt.Price) });

            foreach (var order in orders)
            {
                Console.WriteLine($"{order.Name}: {order.Name} {order.Model}");
                Console.WriteLine($" - {order.ReportedProblem} | {order.CreatedOn} | {order.TotalPrice}");
            }
        }

        static void ReturnRepairHistory(TechServiceDbContext context)
        {
            var repairs = context.RepairTasks
                .Where(r => r.RepairOrder.Device.Brand == "Lenovo" && r.RepairOrder.Device.Model == "ThinkPad T480" && r.RepairOrder.Device.SerialNumber == "LT480-001")
                .Select(r => r.Description);

            foreach (var repair in repairs)
            {
                Console.WriteLine(repair);
            }
        }
    }
}
