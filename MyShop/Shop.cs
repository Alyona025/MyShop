using System;
using System.Collections.Generic;

namespace MyShop
{

    class Shop
    {
        public List<User> users = new List<User>();
        public List<Product> products = new List<Product>();
        public string Name;

        public Shop(string name)
        {
            Name=name;
        }

        public  int userID;
        public  int userBalance;
        public bool ExistsUserID() // проверяет наличие ID в базе данных
        {
            Console.Write("Введите ID пользователя: ");
            int inputID = Convert.ToInt32(Console.ReadLine());
            userID = inputID;

            foreach (User user in users)
            {
                if (inputID == user.ID)
                {
                    userBalance = user.balance;
                    Console.WriteLine("Пользователь с таким ID есть в базе данных!");
                    Console.WriteLine($"Текущий ID пользователя: {user.ID}");
                    Console.WriteLine("Нажмите любую клавишу, чтобы продолжить...");
                    Console.ReadKey();
                    Console.Clear();
                    return true;
                }
            }

            Console.WriteLine($"Пользователя с ID - {inputID} нет в базе данных");
            Console.WriteLine("Нажмите любую клавишу, чтобы продолжить...");
            Console.ReadKey();
            Console.Clear();
            return false;
        }
    }
}

