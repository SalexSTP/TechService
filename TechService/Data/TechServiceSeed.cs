using TechService.Models;
using TechService.Models.Enums;

namespace TechService.Data
{
    public class TechServiceSeed
    {
        public static void SeedData(TechServiceDbContext context)
        {
            if (context.Customers.Count() == 0)
            {
                var customers = new List<Customer>
                {
                    new Customer    
                    {
                        FullName = "Иван Петров",
                        Phone = "0898898898",
                    },
                    new Customer
                    {
                        FullName = "Мария Георгиева",
                        Phone = null,
                    },
                    new Customer
                    {
                        FullName = "Николай Димитров",
                        Phone = null,
                    },
                };

                var devices = new List<Device>
                {
                    new Device
                    {
                        Brand = "Lenovo",
                        Model = "ThinkPad T480",
                        SerialNumber = "LT480-001",
                        Customer = customers[0],
                    },
                    new Device
                    {
                        Brand = "Dell",
                        Model = "OptiPlex 7070",
                        SerialNumber = "DO7070-002",
                        Customer = customers[0],
                    },
                    new Device
                    {
                        Brand = "HP",
                        Model = "Pavilion 15",
                        SerialNumber = "HP15-003",
                        Customer = customers[1],
                    },
                    new Device
                    {
                        Brand = "Asus",
                        Model = "VivoBook 15",
                        SerialNumber = "AV15-004",
                        Customer = customers[1],
                    },
                    new Device
                    {
                        Brand = "Acer",
                        Model = "Aspire 5",
                        SerialNumber = null,
                        Customer = customers[2],
                    },
                };

                var repairOrders = new List<RepairOrder>
                {
                    new RepairOrder
                    {
                        Device = devices[0],
                        ReportedProblem = "Прегрява и се изключва при натоварване.",
                        CreatedOn = new DateTime(2026, 11, 2),
                        Status = Status.Completed,
                    },
                    new RepairOrder
                    {
                        Device = devices[0],
                        ReportedProblem = "Вентилаторът издава силен шум.",
                        CreatedOn = new DateTime(2026, 11, 20),
                        Status = Status.Received,
                    },
                    new RepairOrder
                    {
                        Device = devices[1],
                        ReportedProblem = "Операционната система не стартира.",
                        CreatedOn = new DateTime(2026, 11, 5),
                        Status = Status.Completed,
                    },
                    new RepairOrder
                    {
                        Device = devices[2],
                        ReportedProblem = "Появява се син екран при работа.",
                        CreatedOn = new DateTime(2026, 11, 23),
                        Status = Status.Received,
                    },
                    new RepairOrder
                    {
                        Device = devices[3],
                        ReportedProblem = "Батерията не се зарежда.",
                        CreatedOn = new DateTime(2026, 11, 25),
                        Status = Status.Received,
                    },
                    new RepairOrder
                    {
                        Device = devices[4],
                        ReportedProblem = "Устройството работи много бавно.",
                        CreatedOn = new DateTime(2026, 11, 10),
                        Status = Status.Completed,
                    },
                };

                var repairTasks = new List<RepairTask>
                {
                    new RepairTask
                    {
                        RepairOrder = repairOrders[0],
                        Description = "Почистване на охлаждането",
                        Price = 40.00m,
                    },
                    new RepairTask
                    {
                        RepairOrder = repairOrders[0],
                        Description = "Смяна на термопаста",
                        Price = 25.00m,
                    },
                    new RepairTask
                    {
                        RepairOrder = repairOrders[1],
                        Description = "Диагностика на вентилатора",
                        Price = 30.00m,
                    },
                    new RepairTask
                    {
                        RepairOrder = repairOrders[1],
                        Description = "Смяна на вентилатор",
                        Price = 70.00m,
                    },
                    new RepairTask
                    {
                        RepairOrder = repairOrders[2],
                        Description = "Преинсталация на операционната система",
                        Price = 60.00m,
                    },
                    new RepairTask
                    {
                        RepairOrder = repairOrders[2],
                        Description = "Инсталиране на драйвери",
                        Price = 20.00m,
                    },
                    new RepairTask
                    {
                        RepairOrder = repairOrders[3],
                        Description = "Диагностика на хардуера",
                        Price = 25.00m,
                    },
                    new RepairTask
                    {
                        RepairOrder = repairOrders[3],
                        Description = "Тест на оперативната памет",
                        Price = 15.00m,
                    },
                    new RepairTask
                    {
                        RepairOrder = repairOrders[4],
                        Description = "Ремонт на буксата за зареждане",
                        Price = 80.00m,
                    },
                    new RepairTask
                    {
                        RepairOrder = repairOrders[4],
                        Description = "Почистване на платката",
                        Price = 30.00m,
                    },
                    new RepairTask
                    {
                        RepairOrder = repairOrders[5],
                        Description = "Смяна на SSD",
                        Price = 50.00m,
                    },
                    new RepairTask
                    {
                        RepairOrder = repairOrders[5],
                        Description = "Клониране на данните",
                        Price = 40.00m,
                    },
                };

                context.Customers.AddRange(customers);
                context.Devices.AddRange(devices);
                context.RepairOrders.AddRange(repairOrders);
                context.RepairTasks.AddRange(repairTasks);

                context.SaveChanges();

                Console.WriteLine("Seeding completed.");
            }
            else
            {
                Console.WriteLine("There is already data in the database.");
            }
        }

        public static void AddEmails(TechServiceDbContext context)
        {
            var ivan = context.Customers.FirstOrDefault(i => i.FullName == "Иван Петров");

            if (ivan != null)
            {
                ivan.Email = "ivan.petrov@example.com";
            }

            var maria = context.Customers.FirstOrDefault(i => i.FullName == "Мария Георгиева");

            if (maria != null)
            {
                maria.Email = "maria.georgieva@example.com";
            }

            context.SaveChanges();
        }

        public static void EditDesciption(TechServiceDbContext context)
        {
            var task = context.RepairTasks.FirstOrDefault(t => t.Description == "Почистване на охлаждането");

            if (task != null)
            {
                task.Description = "Почистване на охладителната система от натрупан прах, демонтаж и почистване на вентилатора, проверка на въздушния поток и измерване на температурите при продължително натоварване. Проверка: текстът се записва успешно, цената на дейността остава 40,00, а броят на дейностите остава 12.";
            }

            context.SaveChanges();
        }

        public static void AddPhones(TechServiceDbContext context)
        {
            var maria = context.Customers.FirstOrDefault(i => i.FullName == "Мария Георгиева");

            if (maria != null)
            {
                maria.Phone = "0888123456";
            }

            var nikolai = context.Customers.FirstOrDefault(i => i.FullName == "Николай Димитров");

            if (nikolai != null)
            {
                nikolai.Phone = "0877654321";
            }

            context.SaveChanges();
        }
    }
}
