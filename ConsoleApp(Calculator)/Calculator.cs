using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_Calculator_
{
    public class Calculator
    {
        public virtual double Add(double a, double b)
        {
            return a + b;
        }

        public virtual double Subtract(double a, double b)
        {
            return a - b;
        }

        public virtual double Multiply(double a, double b)
        {
            return a * b;
        }

        public virtual double Divide(double a, double b)
        {
            if (b == 0)
                throw new DivideByZeroException("Ділення на нуль неможливе!");
            return a / b;
        }
    }
}
