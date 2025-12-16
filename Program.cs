namespace Homework1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.Write("Enter a number between 1 and 100: ");
            //int num = int.Parse(Console.ReadLine());

            //if (num < 1 || num > 100)
            //{
            //    Console.WriteLine("Error: number not in range");
            //}
            //else if (num % 3 == 0 && num % 5 == 0)
            //{
            //    Console.WriteLine("Fizz Buzz");
            //}
            //else if (num % 3 == 0)
            //{
            //    Console.WriteLine("Fizz");
            //}
            //else if (num % 5 == 0)
            //{
            //    Console.WriteLine("Buzz");
            //}
            //else
            //{
            //    Console.WriteLine($"Number: {num}");
            //}

            Console.Write("Enter first number: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            int num2 = int.Parse(Console.ReadLine());

            int start = num1 < num2 ? num1 : num2;
            int end = num1 > num2 ? num1 : num2;

            for (int i = start; i < end; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i);
                }
            }
        }
    }
}
