namespace Task_3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Func<int, bool> isEven = number => number % 2 == 0;
            Func<int, bool> isPositive = number => number > 0;

            for (int i = 1; i <= 10; i++)
            {
                string evenOdd = isEven(i) ? "Even" : "Odd";
                string posNeg = isPositive(i) ? "Positive" : "Negative";
                Console.WriteLine($"{i} is {evenOdd} and {posNeg}");
            }
        }
    }
}
