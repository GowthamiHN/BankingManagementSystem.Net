namespace BankingManagementSystem.Net
{

    // Abstraction & Inheritance: Base abstract class
    public abstract class Account
    {
        // Encapsulation: Backing fields are private, managed via properties
        private string accountNumber;
        private string customerName;

        // protected so derived classes can modify it directly during transactions
        protected double balance;

        // Properties for controlled access (Encapsulation)
        public string AccountNumber
        {
            get { return accountNumber; }
        }

        public string CustomerName
        {
            get { return customerName; }
        }

        public double Balance
        {
            get { return balance; }
        }

        // Constructor
        public Account(string accountNumber, string customerName, double balance)
        {
            this.accountNumber = accountNumber;
            this.customerName = customerName;
            this.balance = balance;
        }

        // Common Method: Deposit
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;
            }
            else
            {
                Console.WriteLine("Invalid deposit amount.");
            }
        }

        // Polymorphism & Abstraction: virtual/abstract methods to be overridden
        // In C#, methods must be explicitly marked 'virtual' or 'abstract' to allow overriding
        public abstract void Withdraw(double amount);
        public abstract void CalculateInterest();

        // Method to display basic details
        public void DisplayDetails()
        {
            Console.WriteLine($"Account: {accountNumber}");
            Console.WriteLine($"Customer: {customerName}");
            Console.WriteLine($"Balance: {balance}");
        }
    }

    // Inheritance: SavingsAccount inherits from Account using the ':' operator
    public class SavingsAccount : Account
    {
        private double interestRate = 0.05; // 5% interest rate example

        // Constructor calling the base class constructor
        public SavingsAccount(string accountNumber, string customerName, double balance)
            : base(accountNumber, customerName, balance)
        {
        }

        // Polymorphism: Using the 'override' keyword to customize Withdraw for Savings
        public override void Withdraw(double amount)
        {
            if (amount <= balance)
            {
                balance -= amount;
            }
            else
            {
                Console.WriteLine("Insufficient funds in Savings Account.");
            }
        }

        // Implementing the abstract interest method
        public override void CalculateInterest()
        {
            double interest = balance * interestRate;
            balance += interest;
            Console.WriteLine($"Interest Added: {interest}");
            Console.WriteLine($"Updated Balance: {balance}");
        }
    }

    // Inheritance: CurrentAccount inherits from Account
    public class CurrentAccount : Account
    {
        private double overdraftLimit = 10000; // Example overdraft limit

        public CurrentAccount(string accountNumber, string customerName, double balance)
            : base(accountNumber, customerName, balance)
        {
        }

        // Polymorphism: Overriding Withdraw to allow overdraft clearance
        public override void Withdraw(double amount)
        {
            if (amount <= (balance + overdraftLimit))
            {
                balance -= amount;
            }
            else
            {
                Console.WriteLine("Overdraft limit exceeded.");
            }
        }

        public override void CalculateInterest()
        {
            Console.WriteLine("Current Accounts do not earn interest.");
        }
    }

    // Main Program
    class Program
    {
        static void Main(string[] args)
        {
            // Polymorphism: Base class reference pointing to a derived class instance
            Account myAccount = new SavingsAccount("1001", "Krishna", 50000);
            Account myAccount1 = new SavingsAccount("2000", "Gowthami", 750000);

            // Display initial details
            myAccount.DisplayDetails();
           
            Console.WriteLine();

            // Calculate interest and display updated metrics matching the Expected Output
            myAccount.CalculateInterest();
            Console.WriteLine();

            myAccount1.DisplayDetails();
            Console.WriteLine();
            myAccount1.CalculateInterest();
        }
    }
}