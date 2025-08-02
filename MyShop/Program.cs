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

            shop.users = saveData.users;
            shop.products= saveData.products;
            int profit = saveData.profit;


            while (true) //начинается цикл
            {
                Console.WriteLine($"Прибыль магазина {shop.Name}: {profit} рублей");
                Console.WriteLine();
                foreach (Product product in shop.products)
                {
                    Console.WriteLine($"{product.Title} цена - {product.Price} рублей, {product.Count} штук, ID: {product.Id}");
                }

                Console.Write("Введите ID пользователя: ");

                int userID = Convert.ToInt32(Console.ReadLine());
                User currentUser = null;
                foreach (User user in shop.users)
                {
                    if (userID == user.userID)
                    {
                        currentUser = user;
                        Console.WriteLine($"Счет пользователя ID:{currentUser.userID} {currentUser.userBalance} руб");
                        break;
                    }
                }           

                if (currentUser == null)
                {
                    throw new Exception("Пользователя с таким ID не существует.");
                }
                Console.Write("Введите ID товара: ");
                int id = int.Parse(Console.ReadLine());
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
                        if (product.Price * count > currentUser.userBalance)
                        {
                            Console.WriteLine("На балансе недостаточно средств.");
                            Console.ReadLine();
                            break;

                        }
                        else //если все условия соблюдены, то выполняется основная команда 
                        {
                            profit += product.Price * count;
                            product.Count -= count;
                            currentUser.userBalance -= product.Price * count;
                            
                            Console.WriteLine($"Теперь на счете у пользователя ID:{userID} {currentUser.userBalance} руб");

                            Console.ReadLine();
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

            } //заканчивается цикл while.

        }

    }

}

