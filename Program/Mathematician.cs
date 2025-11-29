using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Program
{
    public class Mathematician : IResercher
    {
        public string ResearchField { get; set; } = null;

        private string[] _inventions = new string[2];

        public string this[int index]
        {
            get
            {
                return _inventions[index];
            }
        }
        public void Invent()
        {
            Console.WriteLine("Inventing something");
            Thread.Sleep(3000);
            Console.WriteLine("I have invente imaginary numbers");
        }

        public void Investigate()
        {
            Console.WriteLine("Inventing something");
            Thread.Sleep(4000);
            Console.WriteLine("It`s seems 2 + 2 equals 4");
        }
    }
}
