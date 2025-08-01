using System;
using System.Collections.Generic;
using System.IO;        // для работы с файлами
using System.Text.Json;   // для сериализации/десериализации JSON


namespace MyShop
{
    class SaveLoadJson
    {
        const string FILE_NAME = "save.json";
        public static void Save(SaveData saveData) // метод сохранения 
        {

            string jsonString = JsonSerializer.Serialize(saveData);


            File.WriteAllText(FILE_NAME, jsonString);
        }
        public static SaveData Load() //для загрузки данных из файла
        {
            if (File.Exists(FILE_NAME)) // если файл с таким именем есть 
            {

                string jsonString = File.ReadAllText(FILE_NAME);


                return JsonSerializer.Deserialize<SaveData>(jsonString);
            }
            else // создания новых данных по умолчанию, если файл не существует
            {

                return new SaveData(0, new List<Product>()
                {
                    new Product("Хлеб", 25, 20),
                    new Product("Квас", 120, 10),
                    new Product("Сок", 50, 50),                 
                },
                new List<User>()
                { 
                new User (0, 250),
                new User (1, 250),
                new User (2, 250),
                new User (3, 250),
                new User (5, 250),
                new User (13, 250)

                }
                );
            }
            /* Важные моменты:
             File.Exists() — проверяет наличие файла.
             File.ReadAllText(FILE_NAME) — читает весь текст из файла.
             File.WriteAllText(FILE_NAME, jsonString); записывает текстовую строку в файл.
             JsonSerializer.Deserialize<>() — преобразует JSON-строку обратно в объект C#.
             JsonSerializer.Serialize() - преобразует объект в строку в формате JSON.
          */
        }
    }
}
