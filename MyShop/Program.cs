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

            string filename = "products.json";

            SaveData saveData = SaveLoadJson.Load();

            Shop shop = new Shop("Пятёрочка");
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
                Console.Write("Введите ID: ");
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
                        else //если все условия соблюдены, то выполняется основная команда 
                        {
                            profit += product.Price * count;
                            product.Count -= count;
                            SaveLoadJson.Save(new SaveData(profit, shop.products));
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

