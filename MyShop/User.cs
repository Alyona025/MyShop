using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyShop
{
    class User
    {
        public int userID { get; set; }
        public int userBalance { get; set; }

        public User(int userID, int userBalance) 
        {
            this.userID = userID;
            this.userBalance = userBalance;
        }
    }
}
