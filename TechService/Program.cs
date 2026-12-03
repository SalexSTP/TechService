using Microsoft.EntityFrameworkCore;
using TechService.Data;
using TechService.Models;
using TechService.Models.Enums;

namespace TechService
{
    public class Program
    {
        static void Main(string[] args)
        {
            TechServiceDbContext context = new TechServiceDbContext();

            //TechServiceSeed.SeedData(context);

            //ReturnAllCustomersAndDevices(context);

            //ReturnOngoingRapairOrders(context);

            //ReturnRepairHistory(context);

            // TechServiceSeed.AddEmails(context);

            //TechServiceSeed.EditDesciption(context);
            
            TechServiceSeed.AddPhones(context);
        }

        static void ReturnAllCustomersAndDevices(TechServiceDbContext context)
        {
            var customers = context.Customers
                .Select(c => new { c.Id, c.FullName, c.Devices })
                .ToList();

            foreach (var customer in customers)
            {
                Console.WriteLine($"Customer ID: {customer.Id}, Name: {customer.FullName}");

                foreach (var device in customer.Devices)
                {
                    Console.WriteLine($" - Device: {device.Brand} {device.Model}");
                }
            }
        }

        static void ReturnOngoingRapairOrders(TechServiceDbContext context)
        {
            var orders = context.RepairOrders
                .Where(o => o.Status == Status.Received)
                .Select(o => new { o.Device.Customer.FullName, o.Device.Brand, o.Device.Model, o.ReportedProblem, o.CreatedOn, TotalPrice = o.RepairTasks.Sum(rt => rt.Price) });

            foreach (var order in orders)
            {
                Console.WriteLine($"{order.FullName}: {order.FullName} {order.Model}");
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
