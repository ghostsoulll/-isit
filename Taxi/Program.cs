using System;
using System.Collections.Generic;


class Cars
{
    public int Id;
    public string LicensePlate;   
    public string Brand;          
    public string Model;          
    public string Color;          
}


class Drivers
{
    public int Id;
    public string FullName;
    public string Phone;
    public int CarId;             
}


class Customers
{
    public int Id;
    public string FullName;
    public string Phone;
}


class Customs
{
    public int Id;
    public int CarId;             
    public int DriverId;          
    public int CustomerId;        
    public DateTime OrderDate;    
    public string StartAddress;   
    public string EndAddress;     
    public decimal Price;         
}

class Program
{
    static void Main()
    {
        List<Cars> carsList = new List<Cars>();
        List<Drivers> driversList = new List<Drivers>();
        List<Customers> customersList = new List<Customers>();
        List<Customs> customsList = new List<Customs>();

        int nextCarId = 1;
        int nextDriverId = 1;
        int nextCustomerId = 1;
        int nextOrderId = 1;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("СЛУЖБА ТАКСИ");
            Console.WriteLine("1. Добавить автомобиль");
            Console.WriteLine("2. Добавить водителя");
            Console.WriteLine("3. Добавить клиента");
            Console.WriteLine("4. Добавить заказ");
            Console.WriteLine("5. Редактировать автомобиль");
            Console.WriteLine("6. Редактировать водителя");
            Console.WriteLine("7. Редактировать клиента");
            Console.WriteLine("8. Редактировать заказ");
            Console.WriteLine("9. Подсчитать количество заказов за заданный день");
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
                Console.Write("Цвет: ");
                newCar.Color = Console.ReadLine();
                carsList.Add(newCar);
                Console.WriteLine("Автомобиль добавлен!");
                Console.ReadKey();
            }

            
            if (choice == "2")
            {
                if (carsList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте хотя бы один автомобиль!");
                    Console.ReadKey();
                    continue;
                }

                Drivers newDriver = new Drivers();
                newDriver.Id = nextDriverId++;
                Console.Write("ФИО водителя: ");
                newDriver.FullName = Console.ReadLine();
                Console.Write("Телефон: ");
                newDriver.Phone = Console.ReadLine();

                
                Console.WriteLine("\nСписок автомобилей:");
                foreach (Cars c in carsList)
                {
                    Console.WriteLine($"ID: {c.Id} | {c.Brand} {c.Model} ({c.Color}) | Госномер: {c.LicensePlate}");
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
                newDriver.CarId = carId;
                driversList.Add(newDriver);
                Console.WriteLine("Водитель добавлен!");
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
                if (driversList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте водителей!");
                    Console.ReadKey();
                    continue;
                }
                if (customersList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте клиентов!");
                    Console.ReadKey();
                    continue;
                }

                
                Console.WriteLine("\nСписок водителей:");
                foreach (Drivers d in driversList)
                {
                    string carInfo = "без авто";
                    foreach (Cars c in carsList)
                        if (c.Id == d.CarId) carInfo = $"{c.Brand} {c.Model}";
                    Console.WriteLine($"ID: {d.Id} | {d.FullName} (авто: {carInfo}) | Тел: {d.Phone}");
                }
                Console.Write("Введите ID водителя: ");
                int driverId = int.Parse(Console.ReadLine());
                bool driverExists = false;
                Drivers selectedDriver = null;
                foreach (Drivers d in driversList)
                    if (d.Id == driverId) { driverExists = true; selectedDriver = d; break; }
                if (!driverExists)
                {
                    Console.WriteLine("Водитель не найден!");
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

                Customs newOrder = new Customs();
                newOrder.Id = nextOrderId++;
                newOrder.DriverId = driverId;
                newOrder.CustomerId = customerId;
                newOrder.CarId = selectedDriver.CarId; 
                newOrder.OrderDate = DateTime.Now;
                Console.Write("Адрес подачи: ");
                newOrder.StartAddress = Console.ReadLine();
                Console.Write("Адрес назначения: ");
                newOrder.EndAddress = Console.ReadLine();
                Console.Write("Стоимость поездки: ");
                newOrder.Price = decimal.Parse(Console.ReadLine());

                customsList.Add(newOrder);
                Console.WriteLine("Заказ добавлен!");
                Console.ReadKey();
            }

            
            if (choice == "5")
            {
                if (carsList.Count == 0)
                {
                    Console.WriteLine("Нет автомобилей для редактирования!");
                    Console.ReadKey();
                    continue;
                }
                Console.WriteLine("\nСписок автомобилей:");
                foreach (Cars c in carsList)
                {
                    Console.WriteLine($"ID: {c.Id} | {c.Brand} {c.Model} | {c.Color} | {c.LicensePlate}");
                }
                Console.Write("Введите ID автомобиля: ");
                int id = int.Parse(Console.ReadLine());
                Cars carToEdit = null;
                foreach (Cars c in carsList)
                    if (c.Id == id) { carToEdit = c; break; }
                if (carToEdit == null)
                {
                    Console.WriteLine("Автомобиль не найден!");
                }
                else
                {
                    Console.Write($"Новый госномер (был: {carToEdit.LicensePlate}): ");
                    string newPlate = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newPlate)) carToEdit.LicensePlate = newPlate;
                    Console.Write($"Новая марка (была: {carToEdit.Brand}): ");
                    string newBrand = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newBrand)) carToEdit.Brand = newBrand;
                    Console.Write($"Новая модель (была: {carToEdit.Model}): ");
                    string newModel = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newModel)) carToEdit.Model = newModel;
                    Console.Write($"Новый цвет (был: {carToEdit.Color}): ");
                    string newColor = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newColor)) carToEdit.Color = newColor;
                    Console.WriteLine("Автомобиль обновлён!");
                }
                Console.ReadKey();
            }

            
            if (choice == "6")
            {
                if (driversList.Count == 0)
                {
                    Console.WriteLine("Нет водителей для редактирования!");
                    Console.ReadKey();
                    continue;
                }
                Console.WriteLine("\nСписок водителей:");
                foreach (Drivers d in driversList)
                {
                    Console.WriteLine($"ID: {d.Id} | {d.FullName} | Тел: {d.Phone} | ID авто: {d.CarId}");
                }
                Console.Write("Введите ID водителя: ");
                int id = int.Parse(Console.ReadLine());
                Drivers driverToEdit = null;
                foreach (Drivers d in driversList)
                    if (d.Id == id) { driverToEdit = d; break; }
                if (driverToEdit == null)
                {
                    Console.WriteLine("Водитель не найден!");
                }
                else
                {
                    Console.Write($"Новое ФИО (было: {driverToEdit.FullName}): ");
                    string newName = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newName)) driverToEdit.FullName = newName;
                    Console.Write($"Новый телефон (был: {driverToEdit.Phone}): ");
                    string newPhone = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newPhone)) driverToEdit.Phone = newPhone;
                    Console.Write($"Новый ID автомобиля (был: {driverToEdit.CarId}): ");
                    string newCarIdStr = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newCarIdStr))
                    {
                        int newCarId = int.Parse(newCarIdStr);
                        bool carExists = false;
                        foreach (Cars c in carsList)
                            if (c.Id == newCarId) { carExists = true; break; }
                        if (carExists)
                            driverToEdit.CarId = newCarId;
                        else
                            Console.WriteLine("Автомобиль не найден, поле не изменено.");
                    }
                    Console.WriteLine("Водитель обновлён!");
                }
                Console.ReadKey();
            }

            
            if (choice == "7")
            {
                if (customersList.Count == 0)
                {
                    Console.WriteLine("Нет клиентов для редактирования!");
                    Console.ReadKey();
                    continue;
                }
                Console.WriteLine("\nСписок клиентов:");
                foreach (Customers cust in customersList)
                {
                    Console.WriteLine($"ID: {cust.Id} | {cust.FullName} | Тел: {cust.Phone}");
                }
                Console.Write("Введите ID клиента: ");
                int id = int.Parse(Console.ReadLine());
                Customers customerToEdit = null;
                foreach (Customers cust in customersList)
                    if (cust.Id == id) { customerToEdit = cust; break; }
                if (customerToEdit == null)
                {
                    Console.WriteLine("Клиент не найден!");
                }
                else
                {
                    Console.Write($"Новое ФИО (было: {customerToEdit.FullName}): ");
                    string newName = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newName)) customerToEdit.FullName = newName;
                    Console.Write($"Новый телефон (был: {customerToEdit.Phone}): ");
                    string newPhone = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newPhone)) customerToEdit.Phone = newPhone;
                    Console.WriteLine("Клиент обновлён!");
                }
                Console.ReadKey();
            }

            
            if (choice == "8")
            {
                if (customsList.Count == 0)
                {
                    Console.WriteLine("Нет заказов для редактирования!");
                    Console.ReadKey();
                    continue;
                }
                Console.WriteLine("\nСписок заказов:");
                foreach (Customs o in customsList)
                {
                    string driverName = "неизвестно";
                    foreach (Drivers d in driversList)
                        if (d.Id == o.DriverId) driverName = d.FullName;
                    Console.WriteLine($"ID: {o.Id} | Водитель: {driverName} | Дата: {o.OrderDate} | Сумма: {o.Price}");
                }
                Console.Write("Введите ID заказа: ");
                int id = int.Parse(Console.ReadLine());
                Customs orderToEdit = null;
                foreach (Customs o in customsList)
                    if (o.Id == id) { orderToEdit = o; break; }
                if (orderToEdit == null)
                {
                    Console.WriteLine("Заказ не найден!");
                }
                else
                {
                    Console.Write($"Новый адрес подачи (был: {orderToEdit.StartAddress}): ");
                    string newStart = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newStart)) orderToEdit.StartAddress = newStart;
                    Console.Write($"Новый адрес назначения (был: {orderToEdit.EndAddress}): ");
                    string newEnd = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newEnd)) orderToEdit.EndAddress = newEnd;
                    Console.Write($"Новая стоимость (была: {orderToEdit.Price}): ");
                    string newPrice = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newPrice)) orderToEdit.Price = decimal.Parse(newPrice);
                    Console.WriteLine("Заказ обновлён!");
                }
                Console.ReadKey();
            }

            
            if (choice == "9")
            {
                if (customsList.Count == 0)
                {
                    Console.WriteLine("Нет заказов!");
                    Console.ReadKey();
                    continue;
                }
                Console.Write("Введите дату (в формате ГГГГ-ММ-ДД): ");
                DateTime targetDate;
                if (!DateTime.TryParse(Console.ReadLine(), out targetDate))
                {
                    Console.WriteLine("Неверный формат даты!");
                    Console.ReadKey();
                    continue;
                }
                int count = 0;
                foreach (Customs o in customsList)
                {
                    if (o.OrderDate.Date == targetDate.Date)
                        count++;
                }
                Console.WriteLine($"Количество заказов за {targetDate:d}: {count}");
                Console.ReadKey();
            }
        }
    }
}