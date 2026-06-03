using System;
using System.Collections.Generic;


class Airports
{
    public int Id;
    public string Name;
    public string City;       
}


class Flights
{
    public int Id;
    public string FlightNumber;    
    public string Airline;        
    public int DepartureAirportId;
    public int ArrivalAirportId;    
}


class Customers
{
    public int Id;
    public string FullName;
    public string Passport;       
}


class Tickets
{
    public int Id;
    public int FlightId;           
    public int CustomerId;         
    public decimal Price;           
    public DateTime SaleDate;       
}

class Program
{
    static void Main()
    {
        List<Airports> airportsList = new List<Airports>();
        List<Flights> flightsList = new List<Flights>();
        List<Customers> customersList = new List<Customers>();
        List<Tickets> ticketsList = new List<Tickets>();

        int nextAirportId = 1;
        int nextFlightId = 1;
        int nextCustomerId = 1;
        int nextTicketId = 1;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("АВИАБИЛЕТЫ");
            Console.WriteLine("1. Добавить аэропорт");
            Console.WriteLine("2. Добавить рейс");
            Console.WriteLine("3. Добавить клиента");
            Console.WriteLine("4. Оформить продажу билета");
            Console.WriteLine("5. Подсчитать сумму выручки за билеты");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");
            string choice = Console.ReadLine();

            if (choice == "0") break;

            
            if (choice == "1")
            {
                Airports newAirport = new Airports();
                newAirport.Id = nextAirportId++;
                Console.Write("Название аэропорта: ");
                newAirport.Name = Console.ReadLine();
                Console.Write("Город: ");
                newAirport.City = Console.ReadLine();
                airportsList.Add(newAirport);
                Console.WriteLine("Аэропорт добавлен!");
                Console.ReadKey();
            }

            
            if (choice == "2")
            {
                
                if (airportsList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте хотя бы один аэропорт!");
                    Console.ReadKey();
                    continue;
                }

                Flights newFlight = new Flights();
                newFlight.Id = nextFlightId++;
                Console.Write("Номер рейса: ");
                newFlight.FlightNumber = Console.ReadLine();
                Console.Write("Авиакомпания: ");
                newFlight.Airline = Console.ReadLine();

                
                Console.WriteLine("\nСписок аэропортов для отправления:");
                foreach (Airports a in airportsList)
                {
                    Console.WriteLine($"ID: {a.Id} | {a.Name} ({a.City})");
                }
                Console.Write("Введите ID аэропорта отправления: ");
                int depId = int.Parse(Console.ReadLine());

                bool depExists = false;
                foreach (Airports a in airportsList)
                {
                    if (a.Id == depId)
                    {
                        depExists = true;
                        break;
                    }
                }
                if (!depExists)
                {
                    Console.WriteLine("Аэропорт с таким ID не найден!");
                    Console.ReadKey();
                    continue;
                }
                newFlight.DepartureAirportId = depId;

                
                Console.WriteLine("\nСписок аэропортов для прибытия:");
                foreach (Airports a in airportsList)
                {
                    Console.WriteLine($"ID: {a.Id} | {a.Name} ({a.City})");
                }
                Console.Write("Введите ID аэропорта прибытия: ");
                int arrId = int.Parse(Console.ReadLine());

                bool arrExists = false;
                foreach (Airports a in airportsList)
                {
                    if (a.Id == arrId)
                    {
                        arrExists = true;
                        break;
                    }
                }
                if (!arrExists)
                {
                    Console.WriteLine("Аэропорт с таким ID не найден!");
                    Console.ReadKey();
                    continue;
                }
                newFlight.ArrivalAirportId = arrId;

                flightsList.Add(newFlight);
                Console.WriteLine("Рейс добавлен!");
                Console.ReadKey();
            }

            
            if (choice == "3")
            {
                Customers newCustomer = new Customers();
                newCustomer.Id = nextCustomerId++;
                Console.Write("ФИО клиента: ");
                newCustomer.FullName = Console.ReadLine();
                Console.Write("Номер паспорта: ");
                newCustomer.Passport = Console.ReadLine();
                customersList.Add(newCustomer);
                Console.WriteLine("Клиент добавлен!");
                Console.ReadKey();
            }

            
            if (choice == "4")
            {
                
                if (flightsList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте рейсы!");
                    Console.ReadKey();
                    continue;
                }
                if (customersList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте клиентов!");
                    Console.ReadKey();
                    continue;
                }

                
                Console.WriteLine("\nСписок рейсов:");
                foreach (Flights f in flightsList)
                {
                    
                    string depName = "неизвестно";
                    string arrName = "неизвестно";
                    foreach (Airports a in airportsList)
                    {
                        if (a.Id == f.DepartureAirportId) depName = a.Name;
                        if (a.Id == f.ArrivalAirportId) arrName = a.Name;
                    }
                    Console.WriteLine($"ID: {f.Id} | Рейс: {f.FlightNumber} | {f.Airline} | {depName} -> {arrName}");
                }

                Console.Write("\nВведите ID рейса: ");
                int flightId = int.Parse(Console.ReadLine());

                bool flightExists = false;
                foreach (Flights f in flightsList)
                {
                    if (f.Id == flightId)
                    {
                        flightExists = true;
                        break;
                    }
                }
                if (!flightExists)
                {
                    Console.WriteLine("Рейс с таким ID не найден!");
                    Console.ReadKey();
                    continue;
                }

                
                Console.WriteLine("\nСписок клиентов:");
                foreach (Customers c in customersList)
                {
                    Console.WriteLine($"ID: {c.Id} | {c.FullName} | Паспорт: {c.Passport}");
                }

                Console.Write("\nВведите ID клиента: ");
                int customerId = int.Parse(Console.ReadLine());

                bool customerExists = false;
                foreach (Customers c in customersList)
                {
                    if (c.Id == customerId)
                    {
                        customerExists = true;
                        break;
                    }
                }
                if (!customerExists)
                {
                    Console.WriteLine("Клиент с таким ID не найден!");
                    Console.ReadKey();
                    continue;
                }

                Console.Write("Введите цену билета (руб): ");
                decimal price;
                if (!decimal.TryParse(Console.ReadLine(), out price))
                {
                    Console.WriteLine("Неверная цена!");
                    Console.ReadKey();
                    continue;
                }

                Tickets newTicket = new Tickets();
                newTicket.Id = nextTicketId++;
                newTicket.FlightId = flightId;
                newTicket.CustomerId = customerId;
                newTicket.Price = price;
                newTicket.SaleDate = DateTime.Now;

                ticketsList.Add(newTicket);
                Console.WriteLine($"Билет оформлен! Дата продажи: {newTicket.SaleDate}");
                Console.ReadKey();
            }

            
            if (choice == "5")
            {
                if (ticketsList.Count == 0)
                {
                    Console.WriteLine("Проданных билетов пока нет.");
                }
                else
                {
                    decimal total = 0;
                    foreach (Tickets t in ticketsList)
                    {
                        total += t.Price;
                    }
                    Console.WriteLine($"Общая сумма выручки за все проданные билеты: {total:F2} руб.");
                }
                Console.ReadKey();
            }
        }
    }
}