using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EncapsulationExample_2
{
    class Account
    {
        private double balance;
        private string pin;
        public void Deposite(double amount)
        {
            if(amount>0)
            {
                balance += amount;
            }
        }
        public void withdraw(double amount,string pincode)
        {
            if(amount <= balance && pin == "1234@E")
            {
                balance -= amount;
                Console.WriteLine("you have entered correct pin");
            }
            else
            {
                Console.WriteLine("you entered wrong pin, Please enter correct pin");
            }
        }
        public double GetBalance()
        {
            return balance;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Account acc = new Account();
            acc.Deposite(5000);
            Console.WriteLine("Enter the Pin");
            string password = Console.ReadLine();
            acc.withdraw(2000,password);
            Console.WriteLine("Balance "+acc.GetBalance());

        }
    }
}
