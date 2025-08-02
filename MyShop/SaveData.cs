using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyShop
{
    class SaveData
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
