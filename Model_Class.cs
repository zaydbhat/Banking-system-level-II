using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banking_system_level_II
{
    internal class Model_Class
    {
        string AccNum;
        string AccName;
        int amount;

        public void setAccountDetails(string AccName)
        {
            
            this.AccName = AccName;

        }

        public void getAccountDetails()
        {
           
            Console.WriteLine("Account Name: " + this.AccName);
        }
    }

    interface Payment_system
    {
        void Deposit(int amount, string AccNum);
        void Withdraw(int amount, string AccNum);
    }

    class UPI : Model_Class, Payment_system
    {
        public void Deposit(int amount, string AccNum)
        {
            Console.WriteLine("Deposited " + amount + " using UPI " + " to account number " + );
                
        }
        public void Withdraw(int amount, string AccNum)
        {
            Console.WriteLine("Withdrew " + amount + " using UPI.");
        }
    }
    
    class WireTransfer : Model_Class, Payment_system
    {
        public void Deposit(int amount, string AccNum)
        {
            Console.WriteLine("Deposited " + amount + " using Wire Transfer.");
        }
        public void Withdraw(int amount, string AccNum)
        {
            Console.WriteLine("Withdrew " + amount + " using Wire Transfer.");
        }

    }

    class Cheque : Model_Class, Payment_system
    {
        public void Deposit(int amount, string AccNum)
        {
            Console.WriteLine("Deposited " + amount + " using Cheque.");
        }
        public void Withdraw(int amount, string AccNum)
        {
            Console.WriteLine("Withdrew " + amount + " using Cheque.");
        }
    }

}
