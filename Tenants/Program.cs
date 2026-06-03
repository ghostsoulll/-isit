using System;
using System.Collections.Generic;


class People
{
    public int Id;
    public string FullName;
    public string Phone;         
}


class Flats
{
    public int Id;
    public int Number;           
    public double Area;          
}


class Setting
{
    public int Id;
    public int PeopleId;
    public int FlatId;
    public DateTime DateMoveIn;   
    public DateTime? DateMoveOut; 
}


class Bills
{
    public int Id;
    public int FlatId;
    public decimal Amount;        
    public DateTime Date;         
    public string Description;    
}

class Program
{
    static void Main()
    {
        List<People> peopleList = new List<People>();
        List<Flats> flatsList = new List<Flats>();
        List<Setting> settingsList = new List<Setting>();
        List<Bills> billsList = new List<Bills>();

        int nextPeopleId = 1;
        int nextFlatId = 1;
        int nextSettingId = 1;
        int nextBillId = 1;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("ЖИЛЬЦЫ (учёт в многоквартирном доме)");
            Console.WriteLine("1. Добавить человека");
            Console.WriteLine("2. Добавить квартиру");
            Console.WriteLine("3. Добавить коммунальный платеж");
            Console.WriteLine("4. Редактировать человека");
            Console.WriteLine("5. Редактировать квартиру");
            Console.WriteLine("6. Редактировать платеж");
            Console.WriteLine("7. Вселить человека в квартиру");
            Console.WriteLine("8. Выселить человека из квартиры");
            Console.WriteLine("9. Подсчёт суммарных коммунальных платежей по дому");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");
            string choice = Console.ReadLine();

            if (choice == "0") break;

            
            if (choice == "1")
            {
                People newPerson = new People();
                newPerson.Id = nextPeopleId++;
                Console.Write("ФИО: ");
                newPerson.FullName = Console.ReadLine();
                Console.Write("Телефон: ");
                newPerson.Phone = Console.ReadLine();
                peopleList.Add(newPerson);
                Console.WriteLine("Человек добавлен!");
                Console.ReadKey();
            }

            
            if (choice == "2")
            {
                Flats newFlat = new Flats();
                newFlat.Id = nextFlatId++;
                Console.Write("Номер квартиры: ");
                newFlat.Number = int.Parse(Console.ReadLine());
                Console.Write("Площадь (кв.м): ");
                newFlat.Area = double.Parse(Console.ReadLine());
                flatsList.Add(newFlat);
                Console.WriteLine("Квартира добавлена!");
                Console.ReadKey();
            }

            
            if (choice == "3")
            {
                if (flatsList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте квартиры!");
                    Console.ReadKey();
                    continue;
                }

                Console.WriteLine("\nСписок квартир:");
                foreach (Flats f in flatsList)
                {
                    Console.WriteLine($"ID: {f.Id} | №{f.Number} | Площадь: {f.Area} кв.м");
                }
                Console.Write("Введите ID квартиры: ");
                int flatId = int.Parse(Console.ReadLine());

                bool flatExists = false;
                foreach (Flats f in flatsList)
                {
                    if (f.Id == flatId) { flatExists = true; break; }
                }
                if (!flatExists)
                {
                    Console.WriteLine("Квартира с таким ID не найдена!");
                    Console.ReadKey();
                    continue;
                }

                Bills newBill = new Bills();
                newBill.Id = nextBillId++;
                newBill.FlatId = flatId;
                Console.Write("Сумма платежа: ");
                newBill.Amount = decimal.Parse(Console.ReadLine());
                Console.Write("Дата платежа (ГГГГ-ММ-ДД): ");
                DateTime date;
                if (!DateTime.TryParse(Console.ReadLine(), out date))
                {
                    Console.WriteLine("Неверный формат, установлена сегодняшняя дата.");
                    date = DateTime.Now;
                }
                newBill.Date = date;
                Console.Write("Описание (например, Электричество, Вода): ");
                newBill.Description = Console.ReadLine();

                billsList.Add(newBill);
                Console.WriteLine("Платеж добавлен!");
                Console.ReadKey();
            }

            
            if (choice == "4")
            {
                if (peopleList.Count == 0)
                {
                    Console.WriteLine("Нет людей для редактирования!");
                    Console.ReadKey();
                    continue;
                }
                Console.WriteLine("\nСписок людей:");
                foreach (People p in peopleList)
                {
                    Console.WriteLine($"ID: {p.Id} | {p.FullName} | Тел: {p.Phone}");
                }
                Console.Write("Введите ID человека для редактирования: ");
                int id = int.Parse(Console.ReadLine());
                People personToEdit = null;
                foreach (People p in peopleList)
                    if (p.Id == id) { personToEdit = p; break; }
                if (personToEdit == null)
                {
                    Console.WriteLine("Человек не найден!");
                }
                else
                {
                    Console.Write($"Новое ФИО (было: {personToEdit.FullName}): ");
                    string newName = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newName))
                        personToEdit.FullName = newName;
                    Console.Write($"Новый телефон (было: {personToEdit.Phone}): ");
                    string newPhone = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newPhone))
                        personToEdit.Phone = newPhone;
                    Console.WriteLine("Данные обновлены!");
                }
                Console.ReadKey();
            }

            
            if (choice == "5")
            {
                if (flatsList.Count == 0)
                {
                    Console.WriteLine("Нет квартир для редактирования!");
                    Console.ReadKey();
                    continue;
                }
                Console.WriteLine("\nСписок квартир:");
                foreach (Flats f in flatsList)
                {
                    Console.WriteLine($"ID: {f.Id} | №{f.Number} | Площадь: {f.Area} кв.м");
                }
                Console.Write("Введите ID квартиры для редактирования: ");
                int id = int.Parse(Console.ReadLine());
                Flats flatToEdit = null;
                foreach (Flats f in flatsList)
                    if (f.Id == id) { flatToEdit = f; break; }
                if (flatToEdit == null)
                {
                    Console.WriteLine("Квартира не найдена!");
                }
                else
                {
                    Console.Write($"Новый номер (было: {flatToEdit.Number}): ");
                    string newNumberStr = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newNumberStr))
                        flatToEdit.Number = int.Parse(newNumberStr);
                    Console.Write($"Новая площадь (было: {flatToEdit.Area}): ");
                    string newAreaStr = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newAreaStr))
                        flatToEdit.Area = double.Parse(newAreaStr);
                    Console.WriteLine("Квартира обновлена!");
                }
                Console.ReadKey();
            }

            
            if (choice == "6")
            {
                if (billsList.Count == 0)
                {
                    Console.WriteLine("Нет платежей для редактирования!");
                    Console.ReadKey();
                    continue;
                }
                Console.WriteLine("\nСписок платежей:");
                foreach (Bills b in billsList)
                {
                    string flatNumber = "неизвестно";
                    foreach (Flats f in flatsList)
                        if (f.Id == b.FlatId) flatNumber = f.Number.ToString();
                    Console.WriteLine($"ID: {b.Id} | Кв.{flatNumber} | {b.Amount} руб. | {b.Date:d} | {b.Description}");
                }
                Console.Write("Введите ID платежа для редактирования: ");
                int id = int.Parse(Console.ReadLine());
                Bills billToEdit = null;
                foreach (Bills b in billsList)
                    if (b.Id == id) { billToEdit = b; break; }
                if (billToEdit == null)
                {
                    Console.WriteLine("Платеж не найден!");
                }
                else
                {
                    Console.Write($"Новая сумма (было: {billToEdit.Amount}): ");
                    string newAmount = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newAmount))
                        billToEdit.Amount = decimal.Parse(newAmount);
                    Console.Write($"Новая дата (было: {billToEdit.Date:d}, формат ГГГГ-ММ-ДД): ");
                    string newDateStr = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newDateStr))
                        billToEdit.Date = DateTime.Parse(newDateStr);
                    Console.Write($"Новое описание (было: {billToEdit.Description}): ");
                    string newDesc = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newDesc))
                        billToEdit.Description = newDesc;
                    Console.WriteLine("Платеж обновлен!");
                }
                Console.ReadKey();
            }

            
            if (choice == "7")
            {
                if (peopleList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте людей!");
                    Console.ReadKey();
                    continue;
                }
                if (flatsList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте квартиры!");
                    Console.ReadKey();
                    continue;
                }

                
                Console.WriteLine("\nСписок людей:");
                foreach (People p in peopleList)
                {
                    Console.WriteLine($"ID: {p.Id} | {p.FullName}");
                }
                Console.Write("Введите ID человека: ");
                int peopleId = int.Parse(Console.ReadLine());

                bool personExists = false;
                foreach (People p in peopleList)
                    if (p.Id == peopleId) { personExists = true; break; }
                if (!personExists)
                {
                    Console.WriteLine("Человек не найден!");
                    Console.ReadKey();
                    continue;
                }

                
                bool alreadyLives = false;
                foreach (Setting s in settingsList)
                {
                    if (s.PeopleId == peopleId && s.DateMoveOut == null)
                    {
                        alreadyLives = true;
                        break;
                    }
                }
                if (alreadyLives)
                {
                    Console.WriteLine("Этот человек уже вселен в одну из квартир (сначала выселите).");
                    Console.ReadKey();
                    continue;
                }

                
                Console.WriteLine("\nСписок квартир:");
                foreach (Flats f in flatsList)
                {
                    Console.WriteLine($"ID: {f.Id} | №{f.Number} | Площадь: {f.Area} кв.м");
                }
                Console.Write("Введите ID квартиры: ");
                int flatId = int.Parse(Console.ReadLine());

                bool flatExists = false;
                foreach (Flats f in flatsList)
                    if (f.Id == flatId) { flatExists = true; break; }
                if (!flatExists)
                {
                    Console.WriteLine("Квартира не найдена!");
                    Console.ReadKey();
                    continue;
                }

                Setting newSetting = new Setting();
                newSetting.Id = nextSettingId++;
                newSetting.PeopleId = peopleId;
                newSetting.FlatId = flatId;
                newSetting.DateMoveIn = DateTime.Now;
                newSetting.DateMoveOut = null;
                settingsList.Add(newSetting);

                Console.WriteLine("Человек вселен в квартиру!");
                Console.ReadKey();
            }

            
            if (choice == "8")
            {
                if (settingsList.Count == 0)
                {
                    Console.WriteLine("Нет записей о вселении!");
                    Console.ReadKey();
                    continue;
                }

                
                Console.WriteLine("\nСписок текущих жильцов:");
                bool hasCurrent = false;
                foreach (Setting s in settingsList)
                {
                    if (s.DateMoveOut == null)
                    {
                        hasCurrent = true;
                        string personName = "неизвестно";
                        foreach (People p in peopleList)
                            if (p.Id == s.PeopleId) { personName = p.FullName; break; }
                        string flatNumber = "неизвестно";
                        foreach (Flats f in flatsList)
                            if (f.Id == s.FlatId) { flatNumber = f.Number.ToString(); break; }
                        Console.WriteLine($"ID проживания: {s.Id} | {personName} | Кв.{flatNumber} | С {s.DateMoveIn:d}");
                    }
                }
                if (!hasCurrent)
                {
                    Console.WriteLine("Нет проживающих в данный момент.");
                    Console.ReadKey();
                    continue;
                }

                Console.Write("Введите ID записи о проживании, которую нужно завершить (выселить): ");
                int settingId = int.Parse(Console.ReadLine());

                Setting settingToEnd = null;
                foreach (Setting s in settingsList)
                {
                    if (s.Id == settingId && s.DateMoveOut == null)
                    {
                        settingToEnd = s;
                        break;
                    }
                }
                if (settingToEnd == null)
                {
                    Console.WriteLine("Запись не найдена или человек уже выселен!");
                }
                else
                {
                    settingToEnd.DateMoveOut = DateTime.Now;
                    Console.WriteLine($"Человек выселен {settingToEnd.DateMoveOut:d}");
                }
                Console.ReadKey();
            }

            
            if (choice == "9")
            {
                if (billsList.Count == 0)
                {
                    Console.WriteLine("Нет добавленных платежей!");
                }
                else
                {
                    decimal total = 0;
                    foreach (Bills b in billsList)
                    {
                        total += b.Amount;
                    }
                    Console.WriteLine($"Суммарные коммунальные платежи по всем квартирам: {total:F2} руб.");
                }
                Console.ReadKey();
            }
        }
    }
}