namespace Task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {


                Action<string> greetAz = name => Console.WriteLine($"Salam, !");
                Action<string> greetEn = name => Console.WriteLine($"Hello, !");
                Action<string> greetTr = name => Console.WriteLine($"Merhaba,!");
                string userName = "Milan";
               GreetAz(userName);
               GreetEn(userName);
               GreetTr(userName);
            }

        static void GreetAz(string userName)
        {
            Console.WriteLine($"Salam, {userName}!");
        }
        static void GreetEn(string userName)
        {
            Console.WriteLine($"Hello, {userName}!");
        }
        static void GreetTr(string userName)
        {
            Console.WriteLine($"Merhaba, {userName}!");
        }
    }
}
    

