/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public interface ICalculator
    {
        int Add(int a, int b);

        int Sub(int a, int b);

        int Mul(int a, int b);

        double Divide(int a, int b);

    }
    public class Calculator : ICalculator
    {
        public int Add(int x, int y)
        {
            return x + y;
        }

        public int Sub(int x, int y)
        {
            return x - y;
        }

        public int Mul(int x, int y)
        {
            return x * y;
        }

        public double Divide(int x, int y)
        {
            if (y == 0)
            {
                throw new DivideByZeroException("Cannot divide by Zero");
            }
            return (double)x / y;
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            Calculator cal = new Calculator();
            int sum = cal.Add(5, 6);
            int sub = cal.Sub(6, 5);
            int mul = cal.Mul(3, 2);
            double div = cal.Divide(15, 3);

            Console.WriteLine("The Sum is: " + sum);
            Console.WriteLine("The Substraction is: " + sub);
            Console.WriteLine("The multiplication is: " + mul);
            Console.WriteLine("The divition is: " + div);


        }
    }
}*/



