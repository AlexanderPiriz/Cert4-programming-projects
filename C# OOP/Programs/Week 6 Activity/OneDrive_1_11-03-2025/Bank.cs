using System;

namespace Properties
{
    class Bank
    {
        static void Main(string[] args)
        {
            BankAccount account1 = new BankAccount("Christopher Nolan", 100000);
            Console.WriteLine("Account Holder: " + account1.AccountHolder);
            Console.WriteLine("Balance: $" + account1.Balance);

            account1.Deposit(50000);
            Console.WriteLine("New Balance after deposit: $" + account1.Balance);

            account1.Withdraw(20000);
            Console.WriteLine("New Balance after withdrawal: $" + account1.Balance);
        }
    }

    class BankAccount
    {
        private string accountHolder;
        private float balance;

        public BankAccount(string holder, float initialBalance)
        {
            this.accountHolder = holder;
            this.balance = initialBalance;
        }

        public string AccountHolder
        {
            get { return accountHolder; }
            set { accountHolder = value; }
        }

        public float Balance
        {
            get { return balance; }
            set { balance = value; }
        }

        public void Deposit(float amount)
        {
            if (amount > 0)
            {
                balance += amount;
            }
        }

        public void Withdraw(float amount)
        {
            if (amount > 0 && amount <= balance)
            {
                balance -= amount;
            }
        }
    }
}

