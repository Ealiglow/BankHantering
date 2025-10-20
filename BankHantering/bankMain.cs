using System;
using System.Collections.Generic;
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
            BankInfo bankInfo = new BankInfo();

            //User start menu
            Console.WriteLine("welcome to the bank management");
            Console.WriteLine("would you like to; add a new person, move money between existing people or log into an existing account");
            Console.WriteLine("[A]Add new person    [B]move money      [C]log into an existing account");

            menuChoice = Console.ReadLine();

            if (menuChoice == "A" || menuChoice == "a")
            {
                AddPerson();
            }
            else if (menuChoice == "B" || menuChoice == "b")
            {
                MoveCurrency();
            }
            else if (menuChoice == "C" || menuChoice == "c")
            {
                LogAccount();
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

            if (menuChoice == "A" || menuChoice == "a")
            {
                AddPerson();
            }
            else
            {
                run();
            }

        }
        public void MoveCurrency()
        {
            //this method lets you go in and move currrency inbetween people and lets you view everyone.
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

            //writes out all the information
            Console.WriteLine(result);
            Console.WriteLine("");
            BankInfo bankInfo = ChoseBankInfo();
            //ChoseBankInfo();
            Console.WriteLine("would you like to add or remove money?");
            Console.WriteLine("[+]Add        [-]Remove");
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

            if (menuChoice == "A" || menuChoice == "a")
            {
                MoveCurrency();
            }
            else
            {
                run();
            }
        }
        public void Remove(BankInfo account)
        {
            Console.WriteLine("how much would you like to remove?");

            int amountToRemove;
            amountToRemove = Convert.ToInt32(Console.ReadLine());
            account.amount -= amountToRemove;
            Console.WriteLine($"{account.name} now have {account.amount}kr on their account");

            Console.WriteLine("would you like to countinue add/remove more currencies or get back to menu");
            Console.WriteLine("[A]Countinue adding/removing more currencies    [B] go back to menu");

            menuChoice = Console.ReadLine();

            if (menuChoice == "A" || menuChoice == "a")
            {
                MoveCurrency();
            }
            else
            {
                run();
            }
        }
        public void LogAccount()
        {

        }

        public BankInfo ChoseBankInfo()
        {
            Console.WriteLine("choose account by typing in the id number");
            //lets you choose which user to start moving currency with by using their Id
            int userChoice;
            BankInfo bankInfo = new BankInfo();
            userChoice = Convert.ToInt32(Console.ReadLine());
            for (int j = 0; j < people.Count(); j++)
            {
                if (people[j].id == userChoice)
                {
                    Console.WriteLine($"you have selected {people[j].name} who has {people[j].amount} kr");
                    return people[j];
                }
            }
            Console.WriteLine("No user found.");
            return new BankInfo();
        }
    }
}
