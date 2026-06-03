using System;
using System.Collections.Generic;


class Goods          
{
    public int Id;           
    public string Name;
    public string Description;
    public decimal Price;
}

class Stores         
{
    public int Id;
    public string Name;
    public string Address;
}

class Storekeepers   
{
    public int Id;
    public string FullName;
    public string Phone;
    public int? StoreId;   
}

class GoodsInStores  
{
    public int Id;
    public int GoodsId;
    public int StoreId;
    public int Quantity;
    public DateTime DateReceived;
}

class Program
{
    static void Main()
    {
        
        List<Goods> goodsList = new List<Goods>();
        List<Stores> storesList = new List<Stores>();
        List<Storekeepers> keepersList = new List<Storekeepers>();
        List<GoodsInStores> goodsInStoresList = new List<GoodsInStores>();

        
        int nextGoodsId = 1;
        int nextStoreId = 1;
        int nextKeeperId = 1;
        int nextGoodsInStoreId = 1;

        while (true)   
        {
            Console.Clear();
            Console.WriteLine("УЧЕТ ТОВАРОВ НА СКЛАДАХ");
            Console.WriteLine("1. Добавить товар");
            Console.WriteLine("2. Показать все товары");
            Console.WriteLine("3. Редактировать товар");
            Console.WriteLine("4. Добавить склад");
            Console.WriteLine("5. Показать склады");
            Console.WriteLine("6. Добавить кладовщика");
            Console.WriteLine("7. Показать кладовщиков");
            Console.WriteLine("8. Привязать кладовщика к складу");
            Console.WriteLine("9. Записать поступление товара на склад");
            Console.WriteLine("10. Показать все поступления");
            Console.WriteLine("0. Выход");
            Console.Write("Ваш выбор: ");
            string choice = Console.ReadLine();

            if (choice == "0") break;

            
            if (choice == "1")
            {
                Goods g = new Goods();
                g.Id = nextGoodsId++;
                Console.Write("Наименование: ");
                g.Name = Console.ReadLine();
                Console.Write("Описание: ");
                g.Description = Console.ReadLine();
                Console.Write("Цена: ");
                g.Price = decimal.Parse(Console.ReadLine()); 
                goodsList.Add(g);
                Console.WriteLine("Товар добавлен. Нажмите любую клавишу...");
                Console.ReadKey();
            }
            
            else if (choice == "2")
            {
                if (goodsList.Count == 0)
                    Console.WriteLine("Товаров нет.");
                else
                    foreach (var g in goodsList)
                        Console.WriteLine($"[{g.Id}] {g.Name} - {g.Price:C} | {g.Description}");
                Console.WriteLine("Нажмите любую клавишу...");
                Console.ReadKey();
            }
            
            else if (choice == "3")
            {
                Console.Write("Введите ID товара для редактирования: ");
                int id = int.Parse(Console.ReadLine());
                Goods found = null;
                
                foreach (var g in goodsList)
                    if (g.Id == id) { found = g; break; }

                if (found == null)
                    Console.WriteLine("Товар не найден.");
                else
                {
                    Console.Write($"Новое имя (было {found.Name}): ");
                    string newName = Console.ReadLine();
                    if (newName != "") found.Name = newName;
                    Console.Write($"Новое описание (было {found.Description}): ");
                    string newDesc = Console.ReadLine();
                    if (newDesc != "") found.Description = newDesc;
                    Console.Write($"Новая цена (было {found.Price}): ");
                    string newPrice = Console.ReadLine();
                    if (newPrice != "") found.Price = decimal.Parse(newPrice);
                    Console.WriteLine("Товар обновлён.");
                }
                Console.ReadKey();
            }
            
            else if (choice == "4")
            {
                Stores s = new Stores();
                s.Id = nextStoreId++;
                Console.Write("Название склада: ");
                s.Name = Console.ReadLine();
                Console.Write("Адрес: ");
                s.Address = Console.ReadLine();
                storesList.Add(s);
                Console.WriteLine("Склад добавлен.");
                Console.ReadKey();
            }
            
            else if (choice == "5")
            {
                if (storesList.Count == 0)
                    Console.WriteLine("Складов нет.");
                else
                    foreach (var s in storesList)
                        Console.WriteLine($"[{s.Id}] {s.Name} (адрес: {s.Address})");
                Console.ReadKey();
            }
            
            else if (choice == "6")
            {
                Storekeepers k = new Storekeepers();
                k.Id = nextKeeperId++;
                Console.Write("ФИО: ");
                k.FullName = Console.ReadLine();
                Console.Write("Телефон: ");
                k.Phone = Console.ReadLine();
                k.StoreId = null;   
                keepersList.Add(k);
                Console.WriteLine("Кладовщик добавлен.");
                Console.ReadKey();
            }
            
            else if (choice == "7")
            {
                if (keepersList.Count == 0)
                    Console.WriteLine("Кладовщиков нет.");
                else
                    foreach (var k in keepersList)
                    {
                        string storeInfo = k.StoreId == null ? "не назначен" : $"склад №{k.StoreId}";
                        Console.WriteLine($"[{k.Id}] {k.FullName}, тел.{k.Phone} -> {storeInfo}");
                    }
                Console.ReadKey();
            }
            
            else if (choice == "8")
            {
                Console.Write("Введите ID кладовщика: ");
                int keeperId = int.Parse(Console.ReadLine());
                Storekeepers keeper = null;
                foreach (var k in keepersList)
                    if (k.Id == keeperId) { keeper = k; break; }

                if (keeper == null)
                    Console.WriteLine("Кладовщик не найден.");
                else
                {
                    Console.Write("Введите ID склада (0 - чтобы снять привязку): ");
                    int storeId = int.Parse(Console.ReadLine());
                    if (storeId == 0)
                        keeper.StoreId = null;
                    else
                    {
                        
                        bool storeExists = false;
                        foreach (var s in storesList)
                            if (s.Id == storeId) { storeExists = true; break; }
                        if (!storeExists)
                            Console.WriteLine("Склад не найден.");
                        else
                            keeper.StoreId = storeId;
                    }
                    Console.WriteLine("Готово.");
                }
                Console.ReadKey();
            }
            
            else if (choice == "9")
            {
                GoodsInStores gi = new GoodsInStores();
                gi.Id = nextGoodsInStoreId++;

                Console.Write("ID товара: ");
                int gid = int.Parse(Console.ReadLine());
                
                bool goodsOk = false;
                foreach (var g in goodsList) if (g.Id == gid) goodsOk = true;
                if (!goodsOk) { Console.WriteLine("Товара с таким ID нет."); Console.ReadKey(); continue; }

                Console.Write("ID склада: ");
                int sid = int.Parse(Console.ReadLine());
                bool storeOk = false;
                foreach (var s in storesList) if (s.Id == sid) storeOk = true;
                if (!storeOk) { Console.WriteLine("Склада с таким ID нет."); Console.ReadKey(); continue; }

                Console.Write("Количество: ");
                int qty = int.Parse(Console.ReadLine());

                gi.GoodsId = gid;
                gi.StoreId = sid;
                gi.Quantity = qty;
                gi.DateReceived = DateTime.Now;
                goodsInStoresList.Add(gi);
                Console.WriteLine("Поступление зарегистрировано.");
                Console.ReadKey();
            }
            
            else if (choice == "10")
            {
                if (goodsInStoresList.Count == 0)
                    Console.WriteLine("Нет поступлений.");
                else
                {
                    foreach (var gi in goodsInStoresList)
                    {
                        
                        string goodsName = "?";
                        foreach (var g in goodsList) if (g.Id == gi.GoodsId) goodsName = g.Name;
                        string storeName = "?";
                        foreach (var s in storesList) if (s.Id == gi.StoreId) storeName = s.Name;
                        Console.WriteLine($"Поступление #{gi.Id}: {goodsName} -> {storeName}, кол-во {gi.Quantity}, дата {gi.DateReceived:yyyy-MM-dd}");
                    }
                }
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("Неверный выбор. Нажмите любую клавишу...");
                Console.ReadKey();
            }
        }
    }
}
