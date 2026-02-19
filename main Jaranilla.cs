/******************************************************************************

                            Online C# Compiler.
                Code, Compile, Run and Debug C# program online.
Write your code in this editor and press "Run" button to execute it.

*******************************************************************************/

using System;

namespace OOPProgram
{
    // Student Class
    class Student
    {
        public string studentID;
        public string name;
        public string course;

        // Constructor
        public Student(string id, string name, string course)
        {
            this.studentID = id;
            this.name = name;
            this.course = course;
        }

        // Method to display student info
        public void displayInfo()
        {
            Console.WriteLine("Student ID: " + studentID);
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Course: " + course);
            Console.WriteLine();
        }
    }

    // BankAccount Class
    class BankAccount
    {
        private string accountNumber;
        private string accountHolder;
        private double balance;

        // Constructor
        public BankAccount(string accNumber, string accHolder, double initialBalance)
        {
            accountNumber = accNumber;
            accountHolder = accHolder;
            balance = initialBalance;
        }

        public void Deposit(double amount)
        {
            balance += amount;
            Console.WriteLine("Deposit Successful!");
        }

        public void Withdraw(double amount)
        {
            if (amount <= balance)
            {
                balance -= amount;
                Console.WriteLine("Withdrawal Successful!");
            }
            else
            {
                Console.WriteLine("Insufficient Balance!");
            }
        }

        public void DisplayBalance()
        {
            Console.WriteLine("Current Balance: " + balance.ToString("F2"));
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Creating Student 2 only
            Student student2 = new Student("2023002", "Jaranilla", "BS Information Technology");
            student2.displayInfo();

            // Creating BankAccount object
            BankAccount account = new BankAccount("123456789", "Jaranilla", 5000.00);

            account.Deposit(500.00);
            account.Withdraw(1000.00);
            account.DisplayBalance();

            Console.ReadLine();
        }
    }
}
