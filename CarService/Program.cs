using System;
using System.Collections.Generic;


class Cars
{
    public int Id;
    public string LicensePlate;   
    public string Brand;          
    public string Model;          
    public int Year;              
}


class Mechanics
{
    public int Id;
    public string FullName;
    public string Specialization; 
}


class Customers
{
    public int Id;
    public string FullName;
    public string Phone;
}


class Repairs
{
    public int Id;
    public int CarId;           
    public int MechanicId;      
    public int CustomerId;      
    public DateTime Date;       
    public decimal Cost;        
    public string Description;  
}

class Program
{
    static void Main()
    {
        List<Cars> carsList = new List<Cars>();
        List<Mechanics> mechanicsList = new List<Mechanics>();
        List<Customers> customersList = new List<Customers>();
        List<Repairs> repairsList = new List<Repairs>();

        int nextCarId = 1;
        int nextMechanicId = 1;
        int nextCustomerId = 1;
        int nextRepairId = 1;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("АВТОСЕРВИС");
            Console.WriteLine("1. Добавить автомобиль");
            Console.WriteLine("2. Добавить мастера");
            Console.WriteLine("3. Добавить клиента");
            Console.WriteLine("4. Добавить выполненный ремонт (заказ)");
            Console.WriteLine("5. Подсчитать число заказов, обработанных каждым мастером");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");
            string choice = Console.ReadLine();

            if (choice == "0") break;

            
            if (choice == "1")
            {
                Cars newCar = new Cars();
                newCar.Id = nextCarId++;
                Console.Write("Госномер: ");
                newCar.LicensePlate = Console.ReadLine();
                Console.Write("Марка: ");
                newCar.Brand = Console.ReadLine();
                Console.Write("Модель: ");
                newCar.Model = Console.ReadLine();
                Console.Write("Год выпуска: ");
                newCar.Year = int.Parse(Console.ReadLine());
                carsList.Add(newCar);
                Console.WriteLine("Автомобиль добавлен!");
                Console.ReadKey();
            }

            
            if (choice == "2")
            {
                Mechanics newMechanic = new Mechanics();
                newMechanic.Id = nextMechanicId++;
                Console.Write("ФИО мастера: ");
                newMechanic.FullName = Console.ReadLine();
                Console.Write("Специализация: ");
                newMechanic.Specialization = Console.ReadLine();
                mechanicsList.Add(newMechanic);
                Console.WriteLine("Мастер добавлен!");
                Console.ReadKey();
            }

            
            if (choice == "3")
            {
                Customers newCustomer = new Customers();
                newCustomer.Id = nextCustomerId++;
                Console.Write("ФИО клиента: ");
                newCustomer.FullName = Console.ReadLine();
                Console.Write("Телефон: ");
                newCustomer.Phone = Console.ReadLine();
                customersList.Add(newCustomer);
                Console.WriteLine("Клиент добавлен!");
                Console.ReadKey();
            }

            
            if (choice == "4")
            {
                
                if (carsList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте автомобили!");
                    Console.ReadKey();
                    continue;
                }
                if (mechanicsList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте мастеров!");
                    Console.ReadKey();
                    continue;
                }
                if (customersList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте клиентов!");
                    Console.ReadKey();
                    continue;
                }

                
                Console.WriteLine("\nСписок автомобилей:");
                foreach (Cars c in carsList)
                {
                    Console.WriteLine($"ID: {c.Id} | {c.Brand} {c.Model} ({c.Year}) | Госномер: {c.LicensePlate}");
                }
                Console.Write("Введите ID автомобиля: ");
                int carId = int.Parse(Console.ReadLine());
                bool carExists = false;
                foreach (Cars c in carsList)
                    if (c.Id == carId) { carExists = true; break; }
                if (!carExists)
                {
                    Console.WriteLine("Автомобиль не найден!");
                    Console.ReadKey();
                    continue;
                }

                
                Console.WriteLine("\nСписок мастеров:");
                foreach (Mechanics m in mechanicsList)
                {
                    Console.WriteLine($"ID: {m.Id} | {m.FullName} ({m.Specialization})");
                }
                Console.Write("Введите ID мастера: ");
                int mechanicId = int.Parse(Console.ReadLine());
                bool mechanicExists = false;
                foreach (Mechanics m in mechanicsList)
                    if (m.Id == mechanicId) { mechanicExists = true; break; }
                if (!mechanicExists)
                {
                    Console.WriteLine("Мастер не найден!");
                    Console.ReadKey();
                    continue;
                }

                
                Console.WriteLine("\nСписок клиентов:");
                foreach (Customers cust in customersList)
                {
                    Console.WriteLine($"ID: {cust.Id} | {cust.FullName} | Тел: {cust.Phone}");
                }
                Console.Write("Введите ID клиента: ");
                int customerId = int.Parse(Console.ReadLine());
                bool customerExists = false;
                foreach (Customers cust in customersList)
                    if (cust.Id == customerId) { customerExists = true; break; }
                if (!customerExists)
                {
                    Console.WriteLine("Клиент не найден!");
                    Console.ReadKey();
                    continue;
                }

                Repairs newRepair = new Repairs();
                newRepair.Id = nextRepairId++;
                newRepair.CarId = carId;
                newRepair.MechanicId = mechanicId;
                newRepair.CustomerId = customerId;
                newRepair.Date = DateTime.Now;
                Console.Write("Стоимость ремонта: ");
                newRepair.Cost = decimal.Parse(Console.ReadLine());
                Console.Write("Описание работ: ");
                newRepair.Description = Console.ReadLine();

                repairsList.Add(newRepair);
                Console.WriteLine("Заказ (ремонт) добавлен!");
                Console.ReadKey();
            }

            
            if (choice == "5")
            {
                if (mechanicsList.Count == 0)
                {
                    Console.WriteLine("Нет добавленных мастеров!");
                    Console.ReadKey();
                    continue;
                }
                if (repairsList.Count == 0)
                {
                    Console.WriteLine("Нет выполненных ремонтов!");
                    Console.ReadKey();
                    continue;
                }

                Console.WriteLine("\nКоличество заказов, обработанных каждым мастером:");
                foreach (Mechanics m in mechanicsList)
                {
                    int count = 0;
                    foreach (Repairs r in repairsList)
                    {
                        if (r.MechanicId == m.Id)
                            count++;
                    }
                    Console.WriteLine($"{m.FullName} ({m.Specialization}): {count} заказ(ов)");
                }
                Console.ReadKey();
            }
        }
    }
}