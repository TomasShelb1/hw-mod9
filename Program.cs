using System.Diagnostics;

namespace hw_mod9
{
    internal class Program
    {
        delegate bool NumberCheck(int n);
        static void Main(string[] args)
        {
            int[] numbers = { 1, 2, 3, 4, 5, 8, 13, 15, 21, 25, 34, 40, 55 };

            Console.WriteLine("Original array: " + string.Join(", ", numbers));
            Console.WriteLine("------------------------------------------");

            //1
            PrintFiltered("Even numbers:", numbers, IsEven);
            PrintFiltered("Odd numbers:", numbers, IsOdd);
            PrintFiltered("Prime numbers:", numbers, IsPrime);
            PrintFiltered("Fibonacci numbers:", numbers, n => n.IsFibonacci());

            Console.WriteLine("------------------------------------------");

            //2
            Action showTime = () => Console.WriteLine("Current time: " + DateTime.Now.ToString("HH:mm:ss"));
            Action showDate = () => Console.WriteLine("Current date: " + DateTime.Now.ToShortDateString());
            Action showDay = () => Console.WriteLine("Current day of week: " + DateTime.Now.DayOfWeek);

            showTime();
            showDate();
            showDay();

            Console.WriteLine("------------------------------------------");

            Func<double, double, double> triangleArea = (b, h) => 0.5 * b * h;
            Func<double, double, double> rectArea = (a, b) => a * b;

            Console.WriteLine("Triangle area: " + triangleArea(10, 5));
            Console.WriteLine("Rectangle area: " + rectArea(4, 7));

            Console.WriteLine("------------------------------------------");

            //3
            int testNum = 21;
            Console.WriteLine($"Is {testNum} fibonacci? " + testNum.IsFibonacci());
            Console.WriteLine("------------------------------------------");

            string testPhrase = "Hello world";
            Console.WriteLine($"Test string: \"{testPhrase}\"");

            //4
            Console.WriteLine("Word count: " + testPhrase.WordCount());

            //5
            Console.WriteLine("Last word length: " + testPhrase.LastWordLength());
        }

        static void PrintFiltered(string label, int[] array, NumberCheck check)
        {
            Console.Write(label.PadRight(20));
            foreach (var item in array)
            {
                if (check(item)) Console.Write(item + " ");
            }
            Console.WriteLine();
        }

        static bool IsEven(int n) => n % 2 == 0;
        static bool IsOdd(int n) => n % 2 != 0;
        static bool IsPrime(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i * i <= n; i++)
                if (n % i == 0) return false;
            return true;
        }
    }

    static class MyExtensions
    {
        //3
        public static bool IsFibonacci(this int n)
        {
            if (n < 0) return false;
            return IsPerfectSquare(5 * n * n + 4) || IsPerfectSquare(5 * n * n - 4);
        }

        private static bool IsPerfectSquare(int x)
        {
            int s = (int)Math.Sqrt(x);
            return s * s == x;
        }

        //4
        public static int WordCount(this string str)
        {
            if (string.IsNullOrWhiteSpace(str)) return 0;
            return str.Split(new[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;
        }

        //5
        public static int LastWordLength(this string str)
        {
            if (string.IsNullOrWhiteSpace(str)) return 0;
            string[] words = str.Trim().Split(' ');
            return words[words.Length - 1].Length;
        }
    }
}
