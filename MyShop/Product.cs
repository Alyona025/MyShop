using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyShop
{
    class Product
    {
        public string Title { get; set; }
        public int Price { get; set; }
        public int Count { get; set; }
        public int Id { get; set; }
        private static int NextId = 0;

        public Product(string title, int price, int count)
        {
            Title = title;
            Price = price;
            Count = count;
            Id = NextId++;
        }



    }
}
