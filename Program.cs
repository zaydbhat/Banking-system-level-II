using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banking_system_level_II
{
    internal class Program
    {
        static void Main(string[] args)
        {
            display();
        }

        public static void display()
        {
            Model_Class m = new Model_Class();

            Console.WriteLine("Welcome to X-Banking system");
            Console.WriteLine("Please enter your account number: ");
            string accNum = Console.ReadLine();
            Console.WriteLine("Please enter your account name: ");
            string accName = Console.ReadLine();
            m.setAccountDetails(accName);

            Console.WriteLine("Welcome " + accName + " bearing account number " + accNum);
            Console.WriteLine("What would you like to do? Deposit or Withdraw? (d/w)");
            char choice = char.Parse(Console.ReadLine());

            if (choice == 'd')
            {
                Console.WriteLine("How much would you like to deposit?");
                int amount = int.Parse(Console.ReadLine());
                Console.WriteLine("How would you like to deposit? UPI, Wire Transfer, Cheque? (u/t/c)");
                char method = char.Parse(Console.ReadLine());

                if (method == 'u')
                {
                    UPI upi = new UPI();
                    upi.setAccountDetails(accName);
                    upi.Deposit(amount,accNum);
                    Console.WriteLine("Would you like to continue banking? (y/n)");
                    string continueBanking = Console.ReadLine();
                    if (continueBanking == "y")
                    {
                        display();
                    }
                    else if (continueBanking == "n")
                    {
                        Console.WriteLine("Thank you for using X-Banking system. Goodbye!");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Exiting.");
                        return;
                    }

                }
                else if (method == 't')
                {
                    WireTransfer wt = new WireTransfer();
                    wt.setAccountDetails(accName);
                    wt.Deposit(amount,accNum);
                    Console.WriteLine("Would you like to continue banking? (y/n)");
                    string continueBanking = Console.ReadLine();
                    if (continueBanking == "y")
                    {
                        display();
                    }
                    else if (continueBanking == "n")
                    {
                        Console.WriteLine("Thank you for using X-Banking system. Goodbye!");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Exiting.");
                        return;
                    }
                }
                else if (method == 'c')
                {
                    Cheque cheque = new Cheque();
                    cheque.setAccountDetails(accName);
                    cheque.Deposit(amount,accNum);
                    Console.WriteLine("Would you like to continue banking? (y/n)");
                    string continueBanking = Console.ReadLine();
                    if (continueBanking == "y")
                    {
                        display();
                    }
                    else if (continueBanking == "n")
                    {
                        Console.WriteLine("Thank you for using X-Banking system. Goodbye!");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Exiting.");
                        return;
                    }
                }
            }
            else if (choice == 'w')
            {
                Console.WriteLine("How much would you like to withdraw?");
                int amount = int.Parse(Console.ReadLine());
                Console.WriteLine("How would you like to withdraw? UPI, Wire Transfer, Cheque? (u/t/c)");

                char method2 = char.Parse(Console.ReadLine());
                if (method2 == 'u')
                {
                    UPI upi = new UPI();
                    upi.setAccountDetails(accName);
                    upi.Withdraw(amount,accNum);
                    Console.WriteLine("Would you like to continue banking? (y/n)");
                    string continueBanking = Console.ReadLine();
                    if (continueBanking == "y")
                    {
                        display();
                    }
                    else if (continueBanking == "n")
                    {
                        Console.WriteLine("Thank you for using X-Banking system. Goodbye!");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Exiting.");
                        return;
                    }
                }
                else if (method2 == 't')
                {
                    WireTransfer wt = new WireTransfer();
                    wt.setAccountDetails(accName);
                    wt.Withdraw(amount,accNum);
                    Console.WriteLine("Would you like to continue banking? (y/n)");
                    string continueBanking = Console.ReadLine();
                    if (continueBanking == "y")
                    {
                        display();
                    }
                    else if (continueBanking == "n")
                    {
                        Console.WriteLine("Thank you for using X-Banking system. Goodbye!");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Exiting.");
                        return;
                    }
                }
                else if (method2 == 'c')
                {
                    Cheque cheque = new Cheque();
                    cheque.setAccountDetails(accName);
                    cheque.Withdraw(amount,accNum);
                    Console.WriteLine("Would you like to continue banking? (y/n)");
                    string continueBanking = Console.ReadLine();
                    if (continueBanking == "y")
                    {
                        display();
                    }
                    else if (continueBanking == "n")
                    {
                        Console.WriteLine("Thank you for using X-Banking system. Goodbye!");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Exiting.");
                        return;
                    }
                }
            }
            else
            {
                Console.WriteLine("Invalid choice. Please try again.");
                display();
            }
        }
    }
}
