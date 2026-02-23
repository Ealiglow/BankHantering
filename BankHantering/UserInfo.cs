using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace BankHantering
{
    internal class Admin : UserInfo
    {
        internal Admin(string name, string password) { }

        internal  Admin() { }
    }
    internal class User : UserInfo
    {
        public int id;
        public int amount;
        internal User(string name, string password, int newAmount=0, int newId=0)
        {
            this.id = newId;
            newId = newId + 1;
            this.name = name;
            this.amount = newAmount;
            this.password = password;
        }
        public User() { }
    }
    internal class AccountInfo
    {
        public string name;
        public int balance;
        public int id;
        internal AccountInfo(string accountName, int accountBalance=0, int accountId = 0)
        {
            this.id = accountId;
            accountId = accountId + 1;
            this.name = accountName;
            this.balance = accountBalance;
        }
    }

    internal class UserInfo
    {
        internal string password;
        public string name;
        public UserInfo() { }
        public UserInfo(string newName, string password)
        {
            
            this.name = newName;
            this.password = password;          

        }
    }
}
