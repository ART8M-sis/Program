using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    public interface IFirst
    {
        void Show();
    }
    public interface ISecond
    {
        void Show();
    }
    public interface IThird
    {
        void Show();
    }

    public class Example1 : IFirst, ISecond, IThird
    {
        void IFirst.Show()
        {
            throw new NotImplementedException();
        }
        void ISecond.Show()
        {
            throw new NotImplementedException();
        }
        void IThird.Show()
        {
            throw new NotImplementedException();
        }
    }
}
