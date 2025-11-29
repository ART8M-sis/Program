using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    public interface IBase1
    {
        string Name { get; }
    }
    public interface IBase2
    {
        void Method(int number);
    }
    public interface IDerived : IBase1, IBase2
    {
        int Method2(double number);
    }

    public class Example : IDerived
    {
        public string Name => throw new NotImplementedException();

        public void Method(int number)
        {
            throw new NotImplementedException();
        }

        public int Method2(double number)
        {
            throw new NotImplementedException();
        }
    }
}
