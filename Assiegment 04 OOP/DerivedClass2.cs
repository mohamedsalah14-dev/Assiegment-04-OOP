using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assiegment_04_OOP
{
    internal class DerivedClass2:BaseClass
    {
        public virtual new void DisplayMassege()
        {
            Console.WriteLine("Message from DerivedClass2");
        }
    }
}
