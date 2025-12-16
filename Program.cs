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

            //Console.Write("Enter first number: ");
            //int num1 = int.Parse(Console.ReadLine());

            //Console.Write("Enter second number: ");
            //int num2 = int.Parse(Console.ReadLine());

            //int start = num1 < num2 ? num1 : num2;
            //int end = num1 > num2 ? num1 : num2;

            //for (int i = start; i < end; i++)
            //{
            //    if (i % 2 == 0)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}

            //Console.Write("Enter number: ");
            //int number = int.Parse(Console.ReadLine());

            //if (number < 0)
            //{
            //    Console.WriteLine("Error");
            //    return;
            //}

            //int original = number;
            //int temp = number;
            //int d = 0;
            //int sumNum = 0;

            //while (temp > 0){
            //    d++;
            //    temp /= 10;
            //}

            //temp = number;

            //while (temp > 0)
            //{
            //    int dig = temp % 10;
            //    sumNum = sumNum + (int)Math.Pow(dig, d); ;
            //    temp /= 10;
            //}

            //if (sumNum == original)
            //    Console.WriteLine($"{original} is an Armstrong number");
            //else
            //    Console.WriteLine($"{original} is not an Armstrong number");

            Console.Write("Enter number: ");
            int number3 = int.Parse(Console.ReadLine());

            int sum = 0;

            for (int i = 1; i < number3; i++)
            {
                if(number3 % i == 0){
                    sum += i;
                }
            }

            if (number3 == sum)
            {
                Console.WriteLine("the number is perfect");
            }
            else
            {
                Console.WriteLine("the number is not perfect");
            }
        }
    }
}
