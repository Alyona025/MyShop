using System;
using System.Collections.Generic;
using System.IO;        // для работы с файлами
using System.Text.Json;   // для сериализации/десериализации JSON

namespace MyShop
{
    class Program
    {
        static void Main()
        {

            SaveData saveData = SaveLoadJson.Load();

            Shop shop = new Shop("Пятёрочка");
            shop.products = saveData.products;
            shop.users = saveData.users;
            int profit = saveData.profit;

            while (true)
            {
                if (shop.ExistsUserID())
                {
                    break;
                }

            }

            while (true) //начинается программа
            {

                Console.Clear();
                CursorManager.MoveCursor(45, 0);
                Console.WriteLine("Команды:");
                CursorManager.MoveCursor(45, 2);
                Console.WriteLine("buy - купить товар;");
                CursorManager.MoveCursor(45, 4);
                Console.WriteLine("view balance - просмотр баланса;");
                CursorManager.MoveCursor(45, 6);
                Console.WriteLine("profit - просмотр прибыли товара.;");

                CursorManager.ReturnsCourses();

                Console.WriteLine($"Текущий ID у пользователя: {shop.userID}");

                foreach (Product product in shop.products)
                {
                    Console.WriteLine($"{product.Title} цена - {product.Price} рублей, {product.Count} штук, ID: {product.Id}");
                }

                Console.Write("Введите в консоль команду: ");
                string command = Console.ReadLine();


                switch (command)
                {
                    case "buy":
                        Console.Write("Введите ID товара: ");
                        int id = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Введите количество: ");
                        int count = int.Parse(Console.ReadLine());

                        bool found = false; // для проверки наличия товара 

                        foreach (Product product in shop.products)
                        {
                            if (id == product.Id)
                            {

                                found = true;

                                if (count < 0)
                                {
                                    Console.WriteLine("Введите положительное число");
                                    Console.ReadLine();
                                }
                                else if (count > product.Count)
                                {
                                    Console.WriteLine("Нет столько товаров");
                                    Console.ReadLine();
                                }
                                else //если все условия соблюдены, то выполняется основная команда 
                                {
                                    profit += product.Price * count;
                                    product.Count -= count;
                                    foreach (User user in shop.users)
                                    {
                                        if (shop.userID == user.ID)
                                        {
                                            user.balance  -= product.Price * count;
                                        }
                                    }                                  
                                    SaveLoadJson.Save(new SaveData(profit, shop.products, shop.users));
                                    break;
                                }
                            }

                        }
                        if (!found)
                        {
                            Console.WriteLine("У магазина нет товара с таким ID");
                            Console.ReadLine();
                        }
                        Console.Clear();
                        break;
                    case "view balance":
                        foreach (User user in shop.users)
                        {
                            if (shop.userID == user.ID)
                            {
                                Console.WriteLine($"Текущий баланс {user.balance} рублей");
                                Console.WriteLine("Нажмите любую клавишу, чтобы продолжить...");
                                Console.ReadKey();
                                Console.Clear();
                            }
                        }

                        break;
                    case "profit":
                        Console.WriteLine($"Прибыль магазина {shop.Name} составляет {profit} руб");
                        break;
                } //заканчивается цикл while.
            }

        }
    }

}



