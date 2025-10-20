using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankHantering
{
    internal class BankInfo
    {
        public string name;
        public int amount;
        public int id;
        public BankInfo() { }

        public BankInfo(string newName, int newAmount, int newId = 0)
        {
            this.id = newId;
            newId = newId + 1;
            this.name = newName;        
            
            
            this.amount = newAmount;
          

        }
    }
}
