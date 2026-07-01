namespace ConsoleApp11_home_
{
    // task 3
    class CreditCard
    {
        public string CardNumber;
        public string Owner;
        public string ExpiryDate;
        public int PIN;
        public double CreditLimit;
        public double Balance;

        public event Action DepositEvent;
        public event Action WithdrawEvent;
        public event Action CreditUsedEvent;
        public event Action LimitReachedEvent;
        public event Action PinChangedEvent;

        public CreditCard(string number, string owner, string date,
            int pin, double limit, double balance)
        {
            CardNumber = number;
            Owner = owner;
            ExpiryDate = date;
            PIN = pin;
            CreditLimit = limit;
            Balance = balance;
        }

        public void Deposit(double amount)
        {
            Balance += amount;

            Console.WriteLine($"Added: {amount}");

            DepositEvent?.Invoke();
        }

        public void Withdraw(double amount)
        {
            Balance -= amount;

            Console.WriteLine($"Spent: {amount}");

            WithdrawEvent?.Invoke();

            if (Balance < 0)
            {
                CreditUsedEvent?.Invoke();
            }

            if (Balance >= CreditLimit)
            {
                LimitReachedEvent?.Invoke();
            }
        }

        public void ChangePIN(int newPin)
        {
            PIN = newPin;

            PinChangedEvent?.Invoke();
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Owner: {Owner}");
            Console.WriteLine($"Card: {CardNumber}");
            Console.WriteLine($"Balance: {Balance}");
            Console.WriteLine($"Credit limit: {CreditLimit}");
        }
    }
    internal class Program
    {
        // task 1
        delegate void ArrayDelegate(int[] array);

        static void ShowEven(int[] array)
        {
            Console.WriteLine("Even numbers:");

            foreach (int number in array)
            {
                if (number % 2 == 0)
                {
                    Console.Write(number + " ");
                }
            }

            Console.WriteLine();
        }

        static void ShowOdd(int[] array)
        {
            Console.WriteLine("Odd numbers:");

            foreach (int number in array)
            {
                if (number % 2 != 0)
                {
                    Console.Write(number + " ");
                }
            }

            Console.WriteLine();
        }

        static bool IsPrime(int number)
        {
            if (number < 2)
            {
                return false;
            }

            for (int i = 2; i < number; i++)
            {
                if (number % i == 0)
                {
                    return false;
                }
            }

            return true;
        }

        static void ShowPrime(int[] array)
        {
            Console.WriteLine("Prime numbers:");

            foreach (int number in array)
            {
                if (IsPrime(number))
                {
                    Console.Write(number + " ");
                }
            }

            Console.WriteLine();
        }

        static bool IsFibonacci(int number)
        {
            int a = 0;
            int b = 1;

            while (b < number)
            {
                int temp = a + b;
                a = b;
                b = temp;
            }

            return number == 0 || number == b;
        }

        static void ShowFibonacci(int[] array)
        {
            Console.WriteLine("Fibonacci numbers:");

            foreach (int number in array)
            {
                if (IsFibonacci(number))
                {
                    Console.Write(number + " ");
                }
            }
        }

        // task 2
        static void ShowTime()
        {
            Console.WriteLine("Current time: " + DateTime.Now.ToLongTimeString());
        }

        static void ShowDate()
        {
            Console.WriteLine("Current date: " + DateTime.Now.ToShortDateString());
        }

        static void ShowDay()
        {
            Console.WriteLine("Day of week: " + DateTime.Now.DayOfWeek);
        }

        static double TriangleArea(double a, double h)
        {
            return a * h / 2;
        }

        static double RectangleArea(double a, double b)
        {
            return a * b;
        }

        static bool IsPositive(double number)
        {
            return number > 0;
        }

        // task 4
        delegate int StringDelegate(string text);

        static int CountVowelss(string text)
        {
            int count = 0;

            string vowels = "aeiouAEIOU";

            foreach (char c in text)
            {
                if (vowels.Contains(c))
                {
                    count++;
                }
            }

            return count;
        }

        static int CountConsonants(string text)
        {
            int count = 0;

            string vowels = "aeiouAEIOU";

            foreach (char c in text)
            {
                if (char.IsLetter(c) && !vowels.Contains(c))
                {
                    count++;
                }
            }

            return count;
        }

        static int GetLength(string text)
        {
            return text.Length;
        }

        // task 5
        delegate void MessageDelegate(string message);

        static void ShowMessage(string message)
        {
            Console.WriteLine("Screen: " + message);
        }

        static void SaveToFile(string message)
        {
            File.AppendAllText("log.txt", message + Environment.NewLine);

            Console.WriteLine("Message saved to file.");
        }

        // task 6
        delegate void NumberDelegate(int number);

        static void CheckPositive(int number)
        {
            if (number > 0)
            {
                Console.WriteLine("Number is positive.");
            }
            else
            {
                Console.WriteLine("Number is not positive.");
            }
        }

        static void CheckEven(int number)
        {
            if (number % 2 == 0)
            {
                Console.WriteLine("Number is even.");
            }
            else
            {
                Console.WriteLine("Number is odd.");
            }
        }




        static void Main(string[] args)
        {
            // task 1
            int[] numbers = { 1, 2, 3, 4, 5, 8, 10, 13, 17, 21 };

            ArrayDelegate del;

            del = ShowEven;
            del(numbers);

            Console.WriteLine();

            del = ShowOdd;
            del(numbers);

            Console.WriteLine();

            del = ShowPrime;
            del(numbers);

            Console.WriteLine();

            del = ShowFibonacci;
            del(numbers);


            // task 2
            Action action;

            action = ShowTime;
            action();

            action = ShowDate;
            action();

            action = ShowDay;
            action();

            Func<double, double, double> func;

            func = TriangleArea;
            Console.WriteLine("Triangle area: " + func(6, 4));

            func = RectangleArea;
            Console.WriteLine("Rectangle area: " + func(5, 8));

            Predicate<double> predicate = IsPositive;

            Console.WriteLine(predicate(10));
            Console.WriteLine(predicate(-5));


            // task 3
            CreditCard card = new CreditCard(
               "1111 2222 3333 4444",
               "Arina",
               "12/29",
               1234,
               5000,
               1000);

            card.DepositEvent += () =>
                Console.WriteLine("Event: Account replenished.");

            card.WithdrawEvent += () =>
                Console.WriteLine("Event: Money spent.");

            card.CreditUsedEvent += () =>
                Console.WriteLine("Event: Credit money is being used.");

            card.LimitReachedEvent += () =>
                Console.WriteLine("Event: Required amount reached.");

            card.PinChangedEvent += () =>
                Console.WriteLine("Event: PIN changed.");
            card.ShowInfo();

            card.Deposit(500);
            card.Withdraw(2000);
            card.ChangePIN(5678);
            card.ShowInfo();

            // task 4
            Console.Write("Enter text: ");

            string text = Console.ReadLine();

            StringDelegate dels;

            dels = CountVowelss;
            Console.WriteLine("Vowels: " + dels(text));

            dels = CountConsonants;
            Console.WriteLine("Consonants: " + dels(text));

            dels = GetLength;
            Console.WriteLine("Length: " + dels(text));


            // task 5
            MessageDelegate message = ShowMessage;
            message += SaveToFile;
            message("Hello!");
            Console.WriteLine("Program finished.");

            // task 6
            Console.Write("Enter number: ");
            int number = Convert.ToInt32(Console.ReadLine());
            NumberDelegate check = CheckPositive;
            check += CheckEven;
            check(number);

        }
    }
}
