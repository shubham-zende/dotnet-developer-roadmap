using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Practice_30_11_26
{
    internal class Practice
    {
        public void AddOf1st10nums()
        {
            int sum = 0, i;
            for (i = 1; i <= 10; i++)
            {
                sum += i;
            }
            Console.WriteLine($"Sum Of first 10 numbers is : {sum}");
        }
        public void Factorial()
        {
            int n, fact = 1;
            Console.WriteLine("Enter a number to find factorial : ");
            n = Convert.ToInt32(Console.ReadLine());
            for (int i = 1; i <= n; i++)
            {
                fact *= i;
            }
            Console.WriteLine($"Factorial of {n} is : {fact}");
        }
        public void PrimeNumber()
        {
            int n, cnt = 0;
            Console.WriteLine("Enter a number to check if it is prime or not : ");
            n = Convert.ToInt32(Console.ReadLine());
            for (int i = 2; i <= n / 2; i++)
            {
                if (n % i == 0)
                {
                    cnt++;
                    break;
                }
            }
            if (cnt > 0)
            {
                Console.WriteLine("not a prime number.");
            }
            else
            {
                Console.WriteLine("is a prime number.");
            }
        }
        public int Fibbonacci(int n)
        {
            if (n <= 1)
                return n;

            return Fibbonacci(n - 1) + Fibbonacci(n - 2);
        }
        public void Fibbonacci1()
        {
            int n = 10, a = 0, b = 1;
            for (int i = 0; i <= n; i++)
            {
                Console.Write(a + " ");
                b = a + b;
                a = b - a;
            }
        }
        public void Fibbonacci2()
        {
            int n = 34, a = 0, b = 1;
            for (; a <= n;)
            {
                Console.WriteLine(a + " ");
                b = a + b;
                a = b - a;
            }
        }

        public void Pattern1()
        {
            int k = 1;
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= 5; j++)
                {
                    Console.Write(k + " ");
                    k++;
                }
                Console.WriteLine();
            }
        }
        public void Pattern2()
        {
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(j + " ");
                }
                Console.WriteLine();
            }

        }
        public void Pattern3()
        {
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(i + " ");
                }
                Console.WriteLine();
            }
        }
        public void Pattern4()
        {
            int k = 5;
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= k; j++)
                {
                    Console.Write(j + " ");
                }
                k--;
                Console.WriteLine();
            }
        }
        public void Pattern5()
        {
            for (int i = 5; i >= 1; i--)
            {
                for (int j = 5; j >= i; j--)
                {
                    Console.Write(j + " ");
                }
                Console.WriteLine();
            }
        }
        public void Pattern6()
        {
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 5; j >= i; j--)
                {
                    Console.Write(j + " ");
                }
                Console.WriteLine();
            }
        }
        public void Pattern7()
        {
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 5; j >= i; j--)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
        }
        public void Pattern8()
        {
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
        }
        public void Pattern9()
        {
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 5; j > i; j--)
                {
                    Console.Write(" ");
                }
                for (int k = 1; k <= i; k++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
        }

        public void CountDigits()
        {
            int n, count = 0;
            Console.WriteLine("Enter a number to count digits : ");
            n = Convert.ToInt32(Console.ReadLine());
            while (n > 0)
            {
                count++;
                n = n / 10;
            }
            Console.WriteLine("Number of digits: " + count);
        }

        public void ReverseNumber()
        {
            int n, rem, sum = 0;
            Console.WriteLine("Enter a number to reverse : ");
            n = Convert.ToInt32(Console.ReadLine());
            while (n > 0)
            {
                rem = n % 10;
                sum = rem + (sum * 10);
                n = n / 10;
            }
            Console.WriteLine($"Reveresed number is : {sum}");
        }
        public void Pallindrome()
        {
            int n = 121, rem, sum = 0;
            int m = n;
            while (n > 0)
            {
                rem = n % 10;
                sum = rem + (sum * 10);
                n = n / 10;
            }
            if (sum == m)
            {
                Console.WriteLine("It is a pallindrome number.");
            }
            else
            {
                Console.WriteLine("It is not a pallindrome number.");
            }
        }
        public void Amstrong()
        {
            int n = 1634, rem, sum = 0, p = 0, m = n;
            while (n > 0)
            {
                p++;
                n = n / 10;
            }
            n = m;
            while (n > 0)
            {
                rem = n % 10;
                sum = sum + (int)Math.Pow(rem, p);
                n = n / 10;
            }
            if (sum == m)
            {
                Console.WriteLine("It is an armstrong number.");
            }
            else
            {
                Console.WriteLine("It is not an armstrong number.");
            }
        }

        public void ForeachExample()
        {
            string[] fruits = { "Apple", "Banana", "Mango", "Orange" };
            foreach(string fruit in fruits)
            {
                Console.WriteLine(fruit + " ");
            }
        }
    }
}