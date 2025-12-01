using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Assiegment_04_OOP
{
    internal class ComplexNumber
    {
        public int Real { get; set; }
        public int Imagine { get; set; }
      
        public static ComplexNumber operator +(ComplexNumber left,ComplexNumber right)
        {
            ComplexNumber Result = new ComplexNumber() {
                Real = (left?.Real ?? 0) + (right?.Real ?? 0),
                Imagine = (left?.Imagine ?? 0) +(right?.Imagine ?? 0),    

          };
            return Result;
        
        }
        public static ComplexNumber operator -(ComplexNumber left, ComplexNumber right)
        {
            ComplexNumber Result = new ComplexNumber()
            {
                Real= (left?.Real??0) - (right?.Real??0),   
                Imagine=(left?.Imagine??0) - (right?.Imagine??0),   
            };
            return Result;
        
        
        }
        public override string ToString()
        {
            return $"{Real}+{Imagine} i ";
        }
             
    }
}
