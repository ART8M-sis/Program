using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    public class Fizik : IResercher
    {
        public void Invent()
        {
            Console.WriteLine("Inventing weight");
        }

        public void Investigate()
        {
            Console.WriteLine("Investigate what is a weight");
        }
    }
}
