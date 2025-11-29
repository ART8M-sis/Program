using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    public class StudentBirthDateComperer : IComparer
    {
        public int Compare(object x, object y)
        {
            if (x is Student st1 && y is Student st2)
            {
                return DateTime.Compare(st1.BirthDate, st2.BirthDate);
            }
            throw new NotImplementedException();
        }
    }
}
