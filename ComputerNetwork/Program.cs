using System;
using System.Collections.Generic;


class Rooms
{
    public int Id;
    public string Name;       
}


class Types
{
    public int Id;
    public string Name;       
    public string Unit;       
}


class Computers
{
    public int Id;
    public string InventoryNumber;   
    public int RoomId;               
}


class Accessories
{
    public int Id;
    public int ComputerId;
    public int TypeId;
    public double Value;             
}

class Program
{
    static void Main()
    {
        List<Rooms> roomsList = new List<Rooms>();
        List<Types> typesList = new List<Types>();
        List<Computers> computersList = new List<Computers>();
        List<Accessories> accessoriesList = new List<Accessories>();

        int nextRoomId = 1;
        int nextTypeId = 1;
        int nextComputerId = 1;
        int nextAccessoryId = 1;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("КОМПЬЮТЕРНАЯ СЕТЬ");
            Console.WriteLine("1. Добавить комнату");
            Console.WriteLine("2. Добавить компьютер");
            Console.WriteLine("3. Добавить тип комплектующего");
            Console.WriteLine("4. Добавить комплектующее");
            Console.WriteLine("5. Редактировать комнату");
            Console.WriteLine("6. Редактировать компьютер");
            Console.WriteLine("7. Редактировать тип комплектующего");
            Console.WriteLine("8. Редактировать комплектующее");
            Console.WriteLine("9. Вывести характеристики всех компьютеров");
            Console.WriteLine("10. Суммарные характеристики (ОЗУ, диски)");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");
            string choice = Console.ReadLine();

            if (choice == "0") break;

            
            if (choice == "1")
            {
                Rooms newRoom = new Rooms();
                newRoom.Id = nextRoomId++;
                Console.Write("Название комнаты (например, А-201): ");
                newRoom.Name = Console.ReadLine();
                roomsList.Add(newRoom);
                Console.WriteLine("Комната добавлена!");
                Console.ReadKey();
            }

            
            if (choice == "2")
            {
                if (roomsList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте хотя бы одну комнату!");
                    Console.ReadKey();
                    continue;
                }

                Computers newComputer = new Computers();
                newComputer.Id = nextComputerId++;
                Console.Write("Инвентарный номер / имя компьютера: ");
                newComputer.InventoryNumber = Console.ReadLine();

                Console.WriteLine("\nСписок комнат:");
                foreach (Rooms r in roomsList)
                {
                    Console.WriteLine($"ID: {r.Id} | {r.Name}");
                }
                Console.Write("Введите ID комнаты: ");
                int roomId = int.Parse(Console.ReadLine());

                bool roomExists = false;
                foreach (Rooms r in roomsList)
                {
                    if (r.Id == roomId)
                    {
                        roomExists = true;
                        break;
                    }
                }
                if (!roomExists)
                {
                    Console.WriteLine("Комната с таким ID не найдена!");
                    Console.ReadKey();
                    continue;
                }
                newComputer.RoomId = roomId;
                computersList.Add(newComputer);
                Console.WriteLine("Компьютер добавлен!");
                Console.ReadKey();
            }

            
            if (choice == "3")
            {
                Types newType = new Types();
                newType.Id = nextTypeId++;
                Console.Write("Название типа (например, ОЗУ, Жесткий диск, Процессор): ");
                newType.Name = Console.ReadLine();
                Console.Write("Единица измерения (например, ГБ, МГц, шт): ");
                newType.Unit = Console.ReadLine();
                typesList.Add(newType);
                Console.WriteLine("Тип комплектующего добавлен!");
                Console.ReadKey();
            }

            
            if (choice == "4")
            {
                if (computersList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте компьютеры!");
                    Console.ReadKey();
                    continue;
                }
                if (typesList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте типы комплектующих!");
                    Console.ReadKey();
                    continue;
                }

                
                Console.WriteLine("\nСписок компьютеров:");
                foreach (Computers c in computersList)
                {
                    string roomName = "неизвестно";
                    foreach (Rooms r in roomsList)
                        if (r.Id == c.RoomId) roomName = r.Name;
                    Console.WriteLine($"ID: {c.Id} | {c.InventoryNumber} (комната {roomName})");
                }
                Console.Write("Введите ID компьютера: ");
                int computerId = int.Parse(Console.ReadLine());
                bool computerExists = false;
                foreach (Computers c in computersList)
                    if (c.Id == computerId) { computerExists = true; break; }
                if (!computerExists)
                {
                    Console.WriteLine("Компьютер не найден!");
                    Console.ReadKey();
                    continue;
                }

                
                Console.WriteLine("\nСписок типов комплектующих:");
                foreach (Types t in typesList)
                {
                    Console.WriteLine($"ID: {t.Id} | {t.Name} ({t.Unit})");
                }
                Console.Write("Введите ID типа: ");
                int typeId = int.Parse(Console.ReadLine());
                bool typeExists = false;
                foreach (Types t in typesList)
                    if (t.Id == typeId) { typeExists = true; break; }
                if (!typeExists)
                {
                    Console.WriteLine("Тип не найден!");
                    Console.ReadKey();
                    continue;
                }

                Console.Write("Введите значение (число): ");
                double value = double.Parse(Console.ReadLine());

                Accessories newAccessory = new Accessories();
                newAccessory.Id = nextAccessoryId++;
                newAccessory.ComputerId = computerId;
                newAccessory.TypeId = typeId;
                newAccessory.Value = value;
                accessoriesList.Add(newAccessory);
                Console.WriteLine("Комплектующее добавлено!");
                Console.ReadKey();
            }

            
            if (choice == "5")
            {
                if (roomsList.Count == 0)
                {
                    Console.WriteLine("Нет комнат для редактирования!");
                    Console.ReadKey();
                    continue;
                }
                Console.WriteLine("\nСписок комнат:");
                foreach (Rooms r in roomsList)
                    Console.WriteLine($"ID: {r.Id} | {r.Name}");
                Console.Write("Введите ID комнаты для редактирования: ");
                int id = int.Parse(Console.ReadLine());
                Rooms roomToEdit = null;
                foreach (Rooms r in roomsList)
                    if (r.Id == id) { roomToEdit = r; break; }
                if (roomToEdit == null)
                    Console.WriteLine("Комната не найдена!");
                else
                {
                    Console.Write($"Новое название (было: {roomToEdit.Name}): ");
                    string newName = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newName))
                        roomToEdit.Name = newName;
                    Console.WriteLine("Комната обновлена!");
                }
                Console.ReadKey();
            }

            
            if (choice == "6")
            {
                if (computersList.Count == 0)
                {
                    Console.WriteLine("Нет компьютеров для редактирования!");
                    Console.ReadKey();
                    continue;
                }
                Console.WriteLine("\nСписок компьютеров:");
                foreach (Computers c in computersList)
                {
                    string roomName = "неизвестно";
                    foreach (Rooms r in roomsList)
                        if (r.Id == c.RoomId) roomName = r.Name;
                    Console.WriteLine($"ID: {c.Id} | {c.InventoryNumber} (комната {roomName})");
                }
                Console.Write("Введите ID компьютера: ");
                int id = int.Parse(Console.ReadLine());
                Computers compToEdit = null;
                foreach (Computers c in computersList)
                    if (c.Id == id) { compToEdit = c; break; }
                if (compToEdit == null)
                    Console.WriteLine("Компьютер не найден!");
                else
                {
                    Console.Write($"Новый инвентарный номер (было: {compToEdit.InventoryNumber}): ");
                    string newInv = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newInv))
                        compToEdit.InventoryNumber = newInv;

                    
                    Console.WriteLine("\nСписок комнат:");
                    foreach (Rooms r in roomsList)
                        Console.WriteLine($"ID: {r.Id} | {r.Name}");
                    Console.Write($"Введите новый ID комнаты (был {compToEdit.RoomId}): ");
                    string newRoomIdStr = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newRoomIdStr))
                    {
                        int newRoomId = int.Parse(newRoomIdStr);
                        bool roomExists = false;
                        foreach (Rooms r in roomsList)
                            if (r.Id == newRoomId) { roomExists = true; break; }
                        if (roomExists)
                            compToEdit.RoomId = newRoomId;
                        else
                            Console.WriteLine("Комната не найдена, поле не изменено.");
                    }
                    Console.WriteLine("Компьютер обновлён!");
                }
                Console.ReadKey();
            }

            
            if (choice == "7")
            {
                if (typesList.Count == 0)
                {
                    Console.WriteLine("Нет типов для редактирования!");
                    Console.ReadKey();
                    continue;
                }
                Console.WriteLine("\nСписок типов:");
                foreach (Types t in typesList)
                    Console.WriteLine($"ID: {t.Id} | {t.Name} ({t.Unit})");
                Console.Write("Введите ID типа: ");
                int id = int.Parse(Console.ReadLine());
                Types typeToEdit = null;
                foreach (Types t in typesList)
                    if (t.Id == id) { typeToEdit = t; break; }
                if (typeToEdit == null)
                    Console.WriteLine("Тип не найден!");
                else
                {
                    Console.Write($"Новое название (было: {typeToEdit.Name}): ");
                    string newName = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newName))
                        typeToEdit.Name = newName;
                    Console.Write($"Новая единица измерения (было: {typeToEdit.Unit}): ");
                    string newUnit = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newUnit))
                        typeToEdit.Unit = newUnit;
                    Console.WriteLine("Тип обновлён!");
                }
                Console.ReadKey();
            }

            
            if (choice == "8")
            {
                if (accessoriesList.Count == 0)
                {
                    Console.WriteLine("Нет комплектующих для редактирования!");
                    Console.ReadKey();
                    continue;
                }
                Console.WriteLine("\nСписок комплектующих:");
                foreach (Accessories a in accessoriesList)
                {
                    string computerName = "неизвестно";
                    foreach (Computers c in computersList)
                        if (c.Id == a.ComputerId) computerName = c.InventoryNumber;
                    string typeName = "неизвестно";
                    foreach (Types t in typesList)
                        if (t.Id == a.TypeId) typeName = t.Name;
                    Console.WriteLine($"ID: {a.Id} | Компьютер: {computerName} | {typeName} = {a.Value}");
                }
                Console.Write("Введите ID комплектующего для редактирования: ");
                int id = int.Parse(Console.ReadLine());
                Accessories accToEdit = null;
                foreach (Accessories a in accessoriesList)
                    if (a.Id == id) { accToEdit = a; break; }
                if (accToEdit == null)
                    Console.WriteLine("Комплектующее не найдено!");
                else
                {
                    Console.Write($"Новое значение (было: {accToEdit.Value}): ");
                    string newVal = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newVal))
                        accToEdit.Value = double.Parse(newVal);
                    Console.WriteLine("Комплектующее обновлено!");
                }
                Console.ReadKey();
            }

            
            if (choice == "9")
            {
                if (computersList.Count == 0)
                {
                    Console.WriteLine("Нет компьютеров!");
                    Console.ReadKey();
                    continue;
                }
                foreach (Computers c in computersList)
                {
                    
                    string roomName = "неизвестно";
                    foreach (Rooms r in roomsList)
                        if (r.Id == c.RoomId) { roomName = r.Name; break; }

                    Console.WriteLine($"\nКомпьютер ID {c.Id}: {c.InventoryNumber} (комната: {roomName})");
                    
                    bool hasAccessories = false;
                    foreach (Accessories a in accessoriesList)
                    {
                        if (a.ComputerId == c.Id)
                        {
                            hasAccessories = true;
                            string typeName = "неизвестно";
                            string unit = "";
                            foreach (Types t in typesList)
                                if (t.Id == a.TypeId) { typeName = t.Name; unit = t.Unit; break; }
                            Console.WriteLine($"  - {typeName}: {a.Value} {unit}");
                        }
                    }
                    if (!hasAccessories)
                        Console.WriteLine("  (нет добавленных комплектующих)");
                }
                Console.ReadKey();
            }

            
            if (choice == "10")
            {
                if (accessoriesList.Count == 0)
                {
                    Console.WriteLine("Нет добавленных комплектующих!");
                    Console.ReadKey();
                    continue;
                }
                
                double totalRam = 0;
                double totalHdd = 0;
                foreach (Accessories a in accessoriesList)
                {
                    
                    string typeName = "";
                    foreach (Types t in typesList)
                        if (t.Id == a.TypeId) { typeName = t.Name.ToLower(); break; }

                    if (typeName == "озу" || typeName == "ram")
                        totalRam += a.Value;
                    else if (typeName.Contains("жесткий диск") || typeName == "hdd" || typeName == "ssd" || typeName.Contains("диск"))
                        totalHdd += a.Value;
                }
                Console.WriteLine($"\nСуммарный объем ОЗУ: {totalRam} ГБ (если значения в ГБ)");
                Console.WriteLine($"Суммарный объем дискового пространства: {totalHdd} ГБ");
                if (totalRam == 0 && totalHdd == 0)
                    Console.WriteLine("Не найдено комплектующих с типами 'ОЗУ' или 'Жесткий диск'. Проверьте названия типов.");
                Console.ReadKey();
            }
        }
    }
}