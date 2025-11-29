using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    public class Student : IComparable
    {
        public int Id { get; set; }
        public string Name { get; set; } = null;
        public DateTime BirthDate { get; set; }

        public int CompareTo(object obj)
        {
            if (obj is Student other)
            {
                return this.Name.CompareTo(other.Name);
            }
            throw new NotImplementedException();
        }

        public override string ToString()
        {
            return $"{Id}. {Name} -- {BirthDate:D}";
        }

    }
}
