using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Net.Security;
using System.Security.Principal;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BankHantering
{
    internal class BankMain
    {
        List<User> people = new List<User>();
        List<AccountInfo> accounts = new List<AccountInfo>();
        //List<Admin> justAdmin = new List<Admin>();
        string menuChoice;

        public void Login()
        {
            Console.Clear();
            User addNewUser = new User("Admin","123");
            people.Add(addNewUser);
            Console.WriteLine("hello, welcomes to your bank");
            Console.WriteLine("To countinue, please log in to/create your account");
            Console.WriteLine("[A]Log in      [B]Create account");
            Console.WriteLine("");


            menuChoice = Console.ReadLine();

            if (menuChoice.ToUpper() == "A")
            {
                LoginOnYOurAccount();

            }
            else if (menuChoice.ToUpper() == "B")
            {
                AddAccount();
            }

        }

        public void LoginOnYOurAccount()
        {
            Console.WriteLine($" user; {people[0].name} password; {people[0].password}");
            string name;
            string password;
            Console.WriteLine("what is your name?");
            name = Console.ReadLine();

            Console.WriteLine("what is your password");
            password = Console.ReadLine();


            
            int idFound = 0;
            for (int i = 0; i < people.Count; i++)
            {
                if (people[i].name == name && people[i].password == password)
                {
                    //find a way to send admin to Run() and otherwise send the rest ot NotAdmin()
                   
                        Menu(people[i]);
                        //people[i].UndestandableProcessName();
                    
                }
                
                else
                {
                    Console.WriteLine("name or password is wrong, try again or add account");
                    Console.WriteLine("[A]Try again     [B]Add new account");
                    menuChoice = Console.ReadLine();

                    if (menuChoice.ToUpper() == "A")
                    {
                        LoginOnYOurAccount();
                    }
                    else if (menuChoice.ToUpper() == "B")
                    {
                        AddAccount();
                    }

                }

            }
           

        }
        public void Menu(User user)
        {
            Console.Clear();

            AccountInfo startAccount = new AccountInfo("Account", user.amount);
            accounts.Add(startAccount);
            //User start menu
            Console.WriteLine($"welcome {user.name} to the bank");
            Console.WriteLine("would you like to; add, remove or move you money between accounts, add a new savings account, view all your accounts, log out");
            Console.WriteLine("[A]Add, remove or move money    [B]Add new savings account      [C]View all your accounts      [D]log out ");

            menuChoice = Console.ReadLine();

            if (menuChoice.ToUpper() == "A")
            {
                ChangingCurrency();
            }

            else if (menuChoice.ToUpper() == "B")
            {
               AddSavingsAccount(user);
            }
            else if (menuChoice.ToUpper() == "C")
            {
                ViewAccounts(user);
            }
            else if (menuChoice.ToUpper() == "D")
            {
                Login();
            }
            else
            {
                Menu(user); 
            }

        }

        public void AdminMenu()
        {
            Console.Clear();
            UserInfo bankInfo = new UserInfo();

            //User start menu
            Console.WriteLine("welcome to the bank management");
            Console.WriteLine("would you like to; add a new person, add, remove or move money from existing accounts, view all accounts and their currecny");
            Console.WriteLine("[A]Add new person    [B]Add or remove money      [C]view all accounts      [D]Change account ");

            menuChoice = Console.ReadLine();

            if (menuChoice.ToUpper() == "A")
            {
                AddAccount();
            }
            
            else if (menuChoice.ToUpper() == "B")
            {
                ChangingCurrency();
            }
            
            else if (menuChoice.ToUpper() == "C")
            {
                ViewUsers();
            }
            else if (menuChoice.ToUpper() == "D")
            {
                LoginOnYOurAccount();
            }

            else
            {
                AdminMenu();
            }

        }


        public void AddAccount()
        {
            User addNewUser = new User();

            
            Console.WriteLine("adding user");
            Console.WriteLine("what is your name?");

            addNewUser.name = Console.ReadLine();
            addNewUser.amount = ReadNumber("how much currency do you have?");

            Console.WriteLine("Add a password");

            addNewUser.password = Console.ReadLine();


            people.Add(addNewUser);

            Console.WriteLine("User added!, press any key to countinue");

            Console.ReadKey();
            Menu(addNewUser);

        }


        /*public void AddPerson()
        {
            //this method lets you add a new feild (people) with all information to a list
            Console.Clear();

            string name;

            Console.WriteLine("what is the persons name?");

            name = Console.ReadLine();

            int currency = ReadNumber("how much do they have on their account?");          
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
        }*/


        int ReadNumber(string prompt)
        {
            int amount;
            Console.WriteLine(prompt);
            while (!Int32.TryParse(Console.ReadLine(), out amount))
                Console.WriteLine($"Not a number, {prompt} ");
            return (amount);
        }


        public void ChangingCurrency()
        {
            //this method lets you go in and move currrency inbetween people and lets you view everyone.
            Console.Clear();

            //writes out all the information
            Console.WriteLine("");
            User userInfo = ChooseBankInfo();
            //ChoseBankInfo();
            Console.WriteLine("would you like to add or remove money, transfer money from one account to the other or go back an choose another account?");
            Console.WriteLine("[+]Add        [-]Remove    [M] move money [B]Back");
            
            string option;
            option = Console.ReadLine();
            
            if (option == "+")
            {
                //using bankInfo so the method Add knows which person that we want to use
                Add(userInfo);
            }
           
            else if (option == "-")
            {
                Remove(userInfo);
            }
           
            else if (option.ToUpper() == "M")
            {
                MoveMoney(userInfo, ChooseBankInfo());
            }
           
            else if (option.ToUpper()== "B")
            {
                ChangingCurrency();
            }
            
            else
            {
                AdminMenu();
            }
        }


        public void Add(User anAccount)
        {
            //this gives us the new added amount by using the choosen account in "choseBankInfo"

            int amountToAdd = ReadNumber("how much would you like to add?");         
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
                AdminMenu();
            }
        }


        public void Remove(User account)
        {
            Console.WriteLine("");

            int amountToRemove = ReadNumber("how much would you like to remove?");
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
                AdminMenu();
            }
        }


        /// <summary>
        /// Transfers money to Account1 from a new chosen account.
        /// </summary>
        /// <param name="account1"></param>
        public void MoveMoney(User account1, User account2)
        {
            Console.WriteLine("");

            int amount1 = account1.amount;
            int amount2 = account2.amount;
            int userInput;
            Console.WriteLine($" you have choosen to move money from {account2.name} who has {account2.amount}kr to {account1.name} who has {account1.amount}kr");
            Console.WriteLine("");
            userInput = ReadNumber("how much would you like to move??");
            Console.WriteLine("");
            
            //checks if the transfer is possible and only transfers if it can
            if (userInput <= amount2)
            {
                account1.amount = amount1 + userInput;
                account2.amount = amount2 - userInput;
                Console.WriteLine($"{account1.name} now has {account1.amount}kr and {account2.name} now has {account2.amount}kr");
            }
            else if (userInput > amount2)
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
                AdminMenu();
            }
        }


        public User ChooseBankInfo()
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

            //lets you choose which user to start moving currency with by using their Id
            int userChoice = ReadNumber("choose account by typing in the id number");
            UserInfo userInfo = new UserInfo();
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
            return new User();
        }


        public void ViewUsers()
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
                AdminMenu();
            }
           
        }


        public void AddSavingsAccount(User user)
        {
            string name;
            int balance;           
            Console.WriteLine("You want to add a new account, to do so please follow the stepse below");
            Console.WriteLine("1. Name the new account");
            Console.WriteLine("2. Add the money you would like on the account");
            Console.WriteLine("3. Go back to start where you can view all accounts now made");

            Console.WriteLine("What is the name of the savings account?");
            name=Console.ReadLine();
            Console.WriteLine("How much money would you like to add?");
            balance = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"you have now created a savings account namned {name} with {balance}kr");
            Console.WriteLine("to see all your current accounts eneter; A, to go back to the menu enter any other key");
            AccountInfo NewAccount = new AccountInfo(name,balance);
            accounts.Add(NewAccount);

            menuChoice = Console.ReadLine();
            if (menuChoice.ToUpper()=="A")
            {
                ViewAccounts(user);
            }
            else
            {
                Menu(user);
            }
        }

        public void ViewAccounts(User user)
        {
            Console.Clear();
            if (accounts.Count() == 0)
            {
                Console.WriteLine("there is currently no accounts here, try adding an account in the main menu by choosing add people");
            }
            else if (accounts.Count() > 0)
            {
                Console.WriteLine("all accounts");

                int numberInList = 0;
                StringBuilder sb = new StringBuilder();

                for (int i = 0; i < accounts.Count(); i++)
                {
                    //sorts all information into seperate lines
                    //each line includes "id(so the user can choose which to click in on), name, amount of money on the account"
                    numberInList++;
                    accounts[i].id = numberInList;
                    sb.AppendLine($"{accounts[i].id} {accounts[i].name} {accounts[i].balance} kr");
                }

                string allAccounts = sb.ToString();

                Console.WriteLine(allAccounts);
            }
            Console.WriteLine("");
            Console.WriteLine("To get back to the menu press any key");
            
            Console.ReadKey();
            Menu(user);


        }

    }
}
