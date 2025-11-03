using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace BankHantering
{
    internal class BankMain
    {
        List<BankInfo> people = new List<BankInfo>();
        string menuChoice;
        public void run()
        {
            Console.Clear();
            BankInfo bankInfo = new BankInfo();

            //User start menu
            Console.WriteLine("welcome to the bank management");
            Console.WriteLine("would you like to; add a new person, add, remove or move money from existing accounts, view all accounts and their currecny");
            Console.WriteLine("[A]Add new person    [B]Add or remove money      [C]view all accounts and their currency");

            menuChoice = Console.ReadLine();

            if (menuChoice.ToUpper() == "A")
            {
                AddPerson();
            }
            else if (menuChoice.ToUpper() == "B")
            {
                ChangingCurrency();
            }
            else if (menuChoice.ToUpper() == "C")
            {
                ViewAccounts();
            }

            else
            {
                run();
            }

        }


        public void AddPerson()
        {
            //this method lets you add a new feild (people) with all information to a list
            Console.Clear();

            string name;
            int currency;

            Console.WriteLine("what is the persons name?");

            name = Console.ReadLine();

            Console.WriteLine("how much does the account have on it?");

            currency = Convert.ToInt32(Console.ReadLine());

            BankInfo bankInfo = new BankInfo(name, currency);

            people.Add(bankInfo);

            Console.WriteLine("would you like to add another person or get back to menu");
            Console.WriteLine("[A] add another person    [B] go back to menu");

            menuChoice = Console.ReadLine();

            if (menuChoice.ToUpper() == "A")
            {
                AddPerson();
            }
            else
            {
                run();
            }

        }
        public void ChangingCurrency()
        {
            //this method lets you go in and move currrency inbetween people and lets you view everyone.
            Console.Clear();

            //writes out all the information
            Console.WriteLine("");
            BankInfo bankInfo = ChooseBankInfo();
            //ChoseBankInfo();
            Console.WriteLine("would you like to add or remove money, transfer money from one account to the other or go back an choose another account?");
            Console.WriteLine("[+]Add        [-]Remove    [M] move money [B]Back");
            string option;
            option = Console.ReadLine();
            if (option == "+")
            {
                //using bankInfo so the method Add knows which person that we want to use
                Add(bankInfo);
            }
            else if (option == "-")
            {
                Remove(bankInfo);
            }
            else if (option.ToUpper() == "M")
            {
                MoveMoney(bankInfo, ChooseBankInfo());
            }
            else if (option.ToUpper()== "B")
            {
                ChangingCurrency();
            }
            else
            {
                run();
            }
        }
        public void Add(BankInfo anAccount)
        {
            //this gives us the new added amount by using the choosen account in "choseBankInfo"
            Console.WriteLine("how much would you like to add?");

            int amountToAdd;
            amountToAdd = Convert.ToInt32(Console.ReadLine());
            anAccount.amount += amountToAdd;
            Console.WriteLine($"{anAccount.name} now have {anAccount.amount}kr on their account");

            Console.WriteLine("would you like to countinue add/remove more currencies or get back to menu");
            Console.WriteLine("[A]Countinue adding/removing more currencies    [B] go back to menu");

            menuChoice = Console.ReadLine();

            if (menuChoice.ToUpper() == "A")
            {
                ChangingCurrency();
            }
            else
            {
                run();
            }
        }
        public void Remove(BankInfo account)
        {
            Console.WriteLine("");
            Console.WriteLine("how much would you like to remove?");

            int amountToRemove;
            amountToRemove = Convert.ToInt32(Console.ReadLine());
            account.amount -= amountToRemove;
            Console.WriteLine($"{account.name} now have {account.amount}kr on their account");

            Console.WriteLine("");

            Console.WriteLine("would you like to countinue add/remove more currencies or get back to menu");
            Console.WriteLine("[A]Countinue adding/removing more currencies    [B] go back to menu");

            menuChoice = Console.ReadLine();

            if (menuChoice.ToUpper() == "A")
            {
                ChangingCurrency();
            }
            else
            {
                run();
            }
        }
        /// <summary>
        /// Transfers money to Account1 from a new chosen account.
        /// </summary>
        /// <param name="account1"></param>
        public void MoveMoney(BankInfo account1, BankInfo account2)
        {
            Console.WriteLine("");

            int amount1 = account1.amount;
            int userinput;
            int amount2 = account2.amount;
            Console.WriteLine($" you have choosen to move money from {account2.name} who has {account2.amount}kr to {account1.name} who has {account1.amount}kr");
            Console.WriteLine("");
            Console.WriteLine("how much would you like to move?");
            userinput = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("");
            //checks if the transfer is possible and only transfers if it can
            if (userinput <= amount2)
            {
                account1.amount = amount1 + userinput;
                account2.amount = amount2 - userinput;
                Console.WriteLine($"{account1.name} now has {account1.amount}kr and {account2.name} now has {account2.amount}kr");
            }
            else if (userinput > amount2)
            {
                Console.WriteLine($"uh-oh, the amount you are trying to move is more than {account2.name} has on their account, no money was moved");
            }
            Console.WriteLine("");

            Console.WriteLine("would you like to countinue transfering currecny between account or get back to menu");
            Console.WriteLine("[A]Countinue transfering currency between accounts    [B] go back to menu");

            menuChoice = Console.ReadLine();

            if (menuChoice.ToUpper() == "A")
            {
                ChangingCurrency();
            }
            else
            {
                run();
            }
        }
        public BankInfo ChooseBankInfo()
        {
            Console.Clear();
            Console.WriteLine("all accounts");

            int numberInList = 0;
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < people.Count(); i++)
            {
                //sorts all information into seperate lines
                //each line includes "id(so the user can choose which to click in on), name, amount of money on the account"
                numberInList++;
                people[i].id = numberInList;
                sb.AppendLine($"id={people[i].id} {people[i].name} {people[i].amount} kr");
            }

            string result = sb.ToString();
           
            Console.WriteLine(result);

            Console.WriteLine("choose account by typing in the id number");
            //lets you choose which user to start moving currency with by using their Id
            int userChoice;
            BankInfo bankInfo = new BankInfo();
            userChoice = Convert.ToInt32(Console.ReadLine());
            for (int j = 0; j < people.Count(); j++)
            {
                if (people[j].id == userChoice)
                {
                    Console.WriteLine("");
                    Console.WriteLine($"you have selected {people[j].name} who has {people[j].amount} kr");
                    return people[j];
                }
            }
            Console.WriteLine("No user found.");
            return new BankInfo();
        }
        public void ViewAccounts()
        {
            Console.Clear();
            if (people.Count() == 0)
            {
                Console.WriteLine("there is currently no accounts here, try adding an account in the main menu by choosing add people");
            }
            else if (people.Count() > 0)
            {
                Console.WriteLine("all accounts");

                int numberInList = 0;
                StringBuilder sb = new StringBuilder();

                for (int i = 0; i < people.Count(); i++)
                {
                    //sorts all information into seperate lines
                    //each line includes "id(so the user can choose which to click in on), name, amount of money on the account"
                    numberInList++;
                    people[i].id = numberInList;
                    sb.AppendLine($"id={people[i].id} {people[i].name} {people[i].amount} kr");
                }

                string result = sb.ToString();

                Console.WriteLine(result);
            }
            Console.WriteLine("");
            Console.WriteLine("would you like to get back to menu?");
            Console.WriteLine("[A] go back to menu");

            menuChoice = Console.ReadLine();

            if (menuChoice.ToUpper()  == "A")
            {
                run();
            }
           
        }
    }
}
