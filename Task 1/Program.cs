namespace Task_1
{


    internal class Program
    {
        // 1. Delegate
        public delegate int MathOperation(int a, int b);

        static void Main(string[] args)
        {
            // 2. Delegate-lərə metod mənimsətmək
            MathOperation addOperation = Add;
            MathOperation subtractOperation = Subtract;
            MathOperation multiplyOperation = Multiply;
            MathOperation divideOperation = Divide;

            int a = 20;
            int b = 10;

            // 3. Delegate vasitəsilə çağırış və nəticələr
            Console.WriteLine($"Addition: {addOperation(a, b)}");
            Console.WriteLine($"Subtraction: {subtractOperation(a, b)}");
            Console.WriteLine($"Multiplication: {multiplyOperation(a, b)}");
            Console.WriteLine($"Division: {divideOperation(a, b)}");
        }

        // 4. Metodlar
        public static int Add(int a, int b)
        {
            return a + b;
        }

        public static int Subtract(int a, int b)
        {
            return a - b;
        }

        public static int Multiply(int a, int b)
        {
            return a * b;
        }

        public static int Divide(int a, int b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Denominator cannot be zero.");
            }
            return a / b;
        }
    }
}

