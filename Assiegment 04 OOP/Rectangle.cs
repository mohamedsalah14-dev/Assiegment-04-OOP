using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assiegment_04_OOP
{
    internal class Rectangle
    {
        public int Width { get; set; }
        public int Hieght { get; set; }
        public Rectangle()
        {
            
        }
        public Rectangle(int width,int hieght)
        {
            Width = width;  
            Hieght = hieght;    
        }
        public Rectangle(int side)
        {
            Width = side;
            Hieght = side;
               
        }
    }
}
