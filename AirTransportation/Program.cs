using System;
using System.Collections.Generic;


class Flights
{
    public int Id;
    public string FlightNumber;   
    public string Airline;        
}


class Airports
{
    public int Id;
    public string Name;           
    public string Code;           
}


class Departures
{
    public int Id;
    public int FlightId;          
    public int AirportId;         
    public DateTime DepartureTime;
}


class Arrivals
{
    public int Id;
    public int FlightId;          
    public int AirportId;         
    public DateTime ArrivalTime;
}

class Program
{
    static void Main()
    {
        List<Flights> flightsList = new List<Flights>();
        List<Airports> airportsList = new List<Airports>();
        List<Departures> departuresList = new List<Departures>();
        List<Arrivals> arrivalsList = new List<Arrivals>();

        int nextFlightId = 1;
        int nextAirportId = 1;
        int nextDepartureId = 1;
        int nextArrivalId = 1;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("АВИАПЕРЕВОЗКИ");
            Console.WriteLine("1. Добавить аэропорт");
            Console.WriteLine("2. Добавить рейс");
            Console.WriteLine("3. Добавить отправление");
            Console.WriteLine("4. Добавить прибытие");
            Console.WriteLine("5. Редактировать аэропорт");
            Console.WriteLine("6. Редактировать рейс");
            Console.WriteLine("7. Редактировать отправление");
            Console.WriteLine("8. Редактировать прибытие");
            Console.WriteLine("9. Вылетевшие, но не прибывшие рейсы");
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
                Console.Write("Код аэропорта (IATA): ");
                newAirport.Code = Console.ReadLine();
                airportsList.Add(newAirport);
                Console.WriteLine("Аэропорт добавлен!");
                Console.ReadKey();
            }

            
            if (choice == "2")
            {
                Flights newFlight = new Flights();
                newFlight.Id = nextFlightId++;
                Console.Write("Номер рейса: ");
                newFlight.FlightNumber = Console.ReadLine();
                Console.Write("Авиакомпания: ");
                newFlight.Airline = Console.ReadLine();
                flightsList.Add(newFlight);
                Console.WriteLine("Рейс добавлен!");
                Console.ReadKey();
            }

            
            if (choice == "3")
            {
                if (flightsList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте рейсы!");
                    Console.ReadKey();
                    continue;
                }
                if (airportsList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте аэропорты!");
                    Console.ReadKey();
                    continue;
                }

                
                Console.WriteLine("\nСписок рейсов:");
                foreach (Flights f in flightsList)
                {
                    Console.WriteLine($"ID: {f.Id} | Номер: {f.FlightNumber} | Авиакомпания: {f.Airline}");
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

                
                Console.WriteLine("\nСписок аэропортов:");
                foreach (Airports a in airportsList)
                {
                    Console.WriteLine($"ID: {a.Id} | Название: {a.Name} | Код: {a.Code}");
                }

                Console.Write("\nВведите ID аэропорта отправления: ");
                int airportId = int.Parse(Console.ReadLine());

                bool airportExists = false;
                foreach (Airports a in airportsList)
                {
                    if (a.Id == airportId)
                    {
                        airportExists = true;
                        break;
                    }
                }
                if (!airportExists)
                {
                    Console.WriteLine("Аэропорт с таким ID не найден!");
                    Console.ReadKey();
                    continue;
                }

                Console.Write("Введите дату и время отправления (например, 2025-05-20 14:30): ");
                DateTime departureTime;
                if (!DateTime.TryParse(Console.ReadLine(), out departureTime))
                {
                    Console.WriteLine("Неверный формат даты!");
                    Console.ReadKey();
                    continue;
                }

                Departures newDeparture = new Departures();
                newDeparture.Id = nextDepartureId++;
                newDeparture.FlightId = flightId;
                newDeparture.AirportId = airportId;
                newDeparture.DepartureTime = departureTime;
                departuresList.Add(newDeparture);

                Console.WriteLine("Отправление добавлено!");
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
                if (airportsList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте аэропорты!");
                    Console.ReadKey();
                    continue;
                }

                
                Console.WriteLine("\nСписок рейсов:");
                foreach (Flights f in flightsList)
                {
                    Console.WriteLine($"ID: {f.Id} | Номер: {f.FlightNumber} | Авиакомпания: {f.Airline}");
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

                
                Console.WriteLine("\nСписок аэропортов:");
                foreach (Airports a in airportsList)
                {
                    Console.WriteLine($"ID: {a.Id} | Название: {a.Name} | Код: {a.Code}");
                }

                Console.Write("\nВведите ID аэропорта прибытия: ");
                int airportId = int.Parse(Console.ReadLine());

                bool airportExists = false;
                foreach (Airports a in airportsList)
                {
                    if (a.Id == airportId)
                    {
                        airportExists = true;
                        break;
                    }
                }
                if (!airportExists)
                {
                    Console.WriteLine("Аэропорт с таким ID не найден!");
                    Console.ReadKey();
                    continue;
                }

                Console.Write("Введите дату и время прибытия (например, 2025-05-20 18:45): ");
                DateTime arrivalTime;
                if (!DateTime.TryParse(Console.ReadLine(), out arrivalTime))
                {
                    Console.WriteLine("Неверный формат даты!");
                    Console.ReadKey();
                    continue;
                }

                Arrivals newArrival = new Arrivals();
                newArrival.Id = nextArrivalId++;
                newArrival.FlightId = flightId;
                newArrival.AirportId = airportId;
                newArrival.ArrivalTime = arrivalTime;
                arrivalsList.Add(newArrival);

                Console.WriteLine("Прибытие добавлено!");
                Console.ReadKey();
            }

            
            if (choice == "5")
            {
                if (airportsList.Count == 0)
                {
                    Console.WriteLine("Нет добавленных аэропортов!");
                    Console.ReadKey();
                    continue;
                }

                Console.WriteLine("\nСписок аэропортов:");
                foreach (Airports a in airportsList)
                {
                    Console.WriteLine($"ID: {a.Id} | Название: {a.Name} | Код: {a.Code}");
                }

                Console.Write("\nВведите ID аэропорта для редактирования: ");
                int id = int.Parse(Console.ReadLine());

                Airports airportToEdit = null;
                foreach (Airports a in airportsList)
                {
                    if (a.Id == id)
                    {
                        airportToEdit = a;
                        break;
                    }
                }

                if (airportToEdit == null)
                {
                    Console.WriteLine("Аэропорт не найден!");
                }
                else
                {
                    Console.Write($"Новое название (было: {airportToEdit.Name}): ");
                    string newName = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newName))
                        airportToEdit.Name = newName;

                    Console.Write($"Новый код (было: {airportToEdit.Code}): ");
                    string newCode = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newCode))
                        airportToEdit.Code = newCode;

                    Console.WriteLine("Аэропорт обновлён!");
                }
                Console.ReadKey();
            }

            
            if (choice == "6")
            {
                if (flightsList.Count == 0)
                {
                    Console.WriteLine("Нет добавленных рейсов!");
                    Console.ReadKey();
                    continue;
                }

                Console.WriteLine("\nСписок рейсов:");
                foreach (Flights f in flightsList)
                {
                    Console.WriteLine($"ID: {f.Id} | Номер: {f.FlightNumber} | Авиакомпания: {f.Airline}");
                }

                Console.Write("\nВведите ID рейса для редактирования: ");
                int id = int.Parse(Console.ReadLine());

                Flights flightToEdit = null;
                foreach (Flights f in flightsList)
                {
                    if (f.Id == id)
                    {
                        flightToEdit = f;
                        break;
                    }
                }

                if (flightToEdit == null)
                {
                    Console.WriteLine("Рейс не найден!");
                }
                else
                {
                    Console.Write($"Номер рейса (было: {flightToEdit.FlightNumber}): ");
                    string newNumber = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newNumber))
                        flightToEdit.FlightNumber = newNumber;

                    Console.Write($"Авиакомпания (было: {flightToEdit.Airline}): ");
                    string newAirline = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newAirline))
                        flightToEdit.Airline = newAirline;

                    Console.WriteLine("Рейс обновлён!");
                }
                Console.ReadKey();
            }

            
            if (choice == "7")
            {
                if (departuresList.Count == 0)
                {
                    Console.WriteLine("Нет добавленных отправлений!");
                    Console.ReadKey();
                    continue;
                }

                
                Console.WriteLine("\nСписок отправлений:");
                foreach (Departures d in departuresList)
                {
                    string flightNumber = "неизвестно";
                    foreach (Flights f in flightsList)
                    {
                        if (f.Id == d.FlightId)
                        {
                            flightNumber = f.FlightNumber;
                            break;
                        }
                    }
                    string airportName = "неизвестно";
                    foreach (Airports a in airportsList)
                    {
                        if (a.Id == d.AirportId)
                        {
                            airportName = a.Name;
                            break;
                        }
                    }
                    Console.WriteLine($"ID: {d.Id} | Рейс: {flightNumber} | Аэропорт: {airportName} | Время: {d.DepartureTime}");
                }

                Console.Write("\nВведите ID отправления для редактирования: ");
                int id = int.Parse(Console.ReadLine());

                Departures departureToEdit = null;
                foreach (Departures d in departuresList)
                {
                    if (d.Id == id)
                    {
                        departureToEdit = d;
                        break;
                    }
                }

                if (departureToEdit == null)
                {
                    Console.WriteLine("Отправление не найдено!");
                }
                else
                {
                    
                    Console.Write($"Новое время отправления (было: {departureToEdit.DepartureTime}, формат: ГГГГ-ММ-ДД ЧЧ:ММ): ");
                    string newTimeStr = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newTimeStr))
                    {
                        DateTime newTime;
                        if (DateTime.TryParse(newTimeStr, out newTime))
                            departureToEdit.DepartureTime = newTime;
                        else
                            Console.WriteLine("Неверный формат, время не изменено.");
                    }

                    
                    Console.WriteLine("\nСписок аэропортов для изменения аэропорта отправления:");
                    foreach (Airports a in airportsList)
                    {
                        Console.WriteLine($"ID: {a.Id} | Название: {a.Name} | Код: {a.Code}");
                    }
                    Console.Write("Введите новый ID аэропорта (или оставьте пустым): ");
                    string newAirportIdStr = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newAirportIdStr))
                    {
                        int newAirportId = int.Parse(newAirportIdStr);
                        bool airportExists = false;
                        foreach (Airports a in airportsList)
                        {
                            if (a.Id == newAirportId)
                            {
                                airportExists = true;
                                break;
                            }
                        }
                        if (airportExists)
                            departureToEdit.AirportId = newAirportId;
                        else
                            Console.WriteLine("Аэропорт не найден, поле не изменено.");
                    }

                    Console.WriteLine("Отправление обновлено!");
                }
                Console.ReadKey();
            }

            
            if (choice == "8")
            {
                if (arrivalsList.Count == 0)
                {
                    Console.WriteLine("Нет добавленных прибытий!");
                    Console.ReadKey();
                    continue;
                }

                Console.WriteLine("\nСписок прибытий:");
                foreach (Arrivals a in arrivalsList)
                {
                    string flightNumber = "неизвестно";
                    foreach (Flights f in flightsList)
                    {
                        if (f.Id == a.FlightId)
                        {
                            flightNumber = f.FlightNumber;
                            break;
                        }
                    }
                    string airportName = "неизвестно";
                    foreach (Airports ap in airportsList)
                    {
                        if (ap.Id == a.AirportId)
                        {
                            airportName = ap.Name;
                            break;
                        }
                    }
                    Console.WriteLine($"ID: {a.Id} | Рейс: {flightNumber} | Аэропорт: {airportName} | Время: {a.ArrivalTime}");
                }

                Console.Write("\nВведите ID прибытия для редактирования: ");
                int id = int.Parse(Console.ReadLine());

                Arrivals arrivalToEdit = null;
                foreach (Arrivals a in arrivalsList)
                {
                    if (a.Id == id)
                    {
                        arrivalToEdit = a;
                        break;
                    }
                }

                if (arrivalToEdit == null)
                {
                    Console.WriteLine("Прибытие не найдено!");
                }
                else
                {
                    Console.Write($"Новое время прибытия (было: {arrivalToEdit.ArrivalTime}, формат: ГГГГ-ММ-ДД ЧЧ:ММ): ");
                    string newTimeStr = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newTimeStr))
                    {
                        DateTime newTime;
                        if (DateTime.TryParse(newTimeStr, out newTime))
                            arrivalToEdit.ArrivalTime = newTime;
                        else
                            Console.WriteLine("Неверный формат, время не изменено.");
                    }

                    Console.WriteLine("\nСписок аэропортов для изменения аэропорта прибытия:");
                    foreach (Airports ap in airportsList)
                    {
                        Console.WriteLine($"ID: {ap.Id} | Название: {ap.Name} | Код: {ap.Code}");
                    }
                    Console.Write("Введите новый ID аэропорта (или оставьте пустым): ");
                    string newAirportIdStr = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newAirportIdStr))
                    {
                        int newAirportId = int.Parse(newAirportIdStr);
                        bool airportExists = false;
                        foreach (Airports ap in airportsList)
                        {
                            if (ap.Id == newAirportId)
                            {
                                airportExists = true;
                                break;
                            }
                        }
                        if (airportExists)
                            arrivalToEdit.AirportId = newAirportId;
                        else
                            Console.WriteLine("Аэропорт не найден, поле не изменено.");
                    }

                    Console.WriteLine("Прибытие обновлено!");
                }
                Console.ReadKey();
            }

            
            if (choice == "9")
            {
                if (departuresList.Count == 0)
                {
                    Console.WriteLine("Нет зарегистрированных отправлений!");
                    Console.ReadKey();
                    continue;
                }

                
                HashSet<int> arrivedFlightIds = new HashSet<int>();
                foreach (Arrivals a in arrivalsList)
                {
                    arrivedFlightIds.Add(a.FlightId);
                }

                
                List<Departures> departedNotArrived = new List<Departures>();
                foreach (Departures d in departuresList)
                {
                    if (!arrivedFlightIds.Contains(d.FlightId))
                    {
                        departedNotArrived.Add(d);
                    }
                }

                if (departedNotArrived.Count == 0)
                {
                    Console.WriteLine("Все вылетевшие рейсы уже прибыли.");
                }
                else
                {
                    Console.WriteLine("\nВылетевшие, но ещё не прибывшие рейсы:");
                    foreach (Departures d in departedNotArrived)
                    {
                        
                        string flightNumber = "неизвестно";
                        foreach (Flights f in flightsList)
                        {
                            if (f.Id == d.FlightId)
                            {
                                flightNumber = f.FlightNumber;
                                break;
                            }
                        }
                        
                        string airportName = "неизвестно";
                        foreach (Airports a in airportsList)
                        {
                            if (a.Id == d.AirportId)
                            {
                                airportName = a.Name;
                                break;
                            }
                        }
                        Console.WriteLine($"Рейс {flightNumber} вылетел из {airportName} в {d.DepartureTime}");
                    }
                }
                Console.ReadKey();
            }
        }
    }
}