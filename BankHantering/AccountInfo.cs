using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace BankHantering
{
    internal class Admin : AccountInfo
    {
        internal Admin(string name, string password) { }

        internal Admin() { }
    }
    internal class User : AccountInfo
    {
        public int id;
        public int amount;
        internal User(string name, string password, int newAmount, int newId=0)
        {
            this.id = newId;
            newId = newId + 1;
            this.name = name;
            this.amount = newAmount;
        }
        public User() { }
    }

    internal class AccountInfo
    {
        internal string password;
        public string name;
        public AccountInfo() { }
        public AccountInfo(string newName, string password)
        {
            
            this.name = newName;
            this.password = password;          

        }
    }
}
