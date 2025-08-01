using System;
using System.Collections.Generic;

namespace MyShop
{
    class SaveData // то, что мы планируем сохранять в json файл
    {
        public int profit { get; set; }
        public List<Product> products { get; set; }
        public List<User> users { get; set; }
        public SaveData(int profit, List<Product> products, List<User> users)

        {
            this.profit=profit;
            this.products=products;
            this.users = users;
        }

        

    }
}
