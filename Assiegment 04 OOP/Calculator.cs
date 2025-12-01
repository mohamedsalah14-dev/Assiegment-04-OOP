using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assiegment_04_OOP
{
    internal class Calculator
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Add(int a,int x)
        {
            return a + x;
        
        }
        public int Add(int a, int b, int c)
        {
            return a + b + c;

        
        }
        public double Add(double a, double b)
        {
            return a + b;
        }
    }
}
