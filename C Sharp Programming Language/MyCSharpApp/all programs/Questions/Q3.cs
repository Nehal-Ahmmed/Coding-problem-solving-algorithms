using System;

class Q3
{
    class BankAccount
    {
        private string _accountHolderName;
        private double _balance;

        public override string ToString()
        {
            return $"AccountHolderName: {_accountHolderName}\nCurrentBalance: {_balance}";
        }

        public string AccountHolderName
        {
            get { return _accountHolderName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Account Holder Name can not be empty.");
                _accountHolderName = value;
            }
        }

        public double Balance
        {
            get { return _balance; }
        }

        public void Deposit(double addedMoney)
        {
            _balance += addedMoney;
        }

        public void Withdraw(double withDrawalMoney)
        {
            if (withDrawalMoney > _balance)
                throw new ArgumentException("Insufficient Balance.");
            _balance -= withDrawalMoney;
        }

        public void DisplayBalance()
        {
            Console.WriteLine("Your current balance is : " + _balance + " BDT");
        }
    }

    public static void q3()
    {
        BankAccount user1 = new BankAccount();
        user1.AccountHolderName = "Nehal Ahmmed";
        user1.DisplayBalance();
        user1.Deposit(10000);
        user1.DisplayBalance();
        user1.Withdraw(500);
        user1.DisplayBalance();
        Console.WriteLine(user1);

    }
}