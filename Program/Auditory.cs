using System;
using System.Collections;

namespace Program
{
    public class Auditory : IEnumerable
    {
        public string Name { get; set; } = null;

        private Student[] _students;

        public Auditory(string name, Student[] students)
        {
            Name = name;
            _students = students;
        }

        public void Sort()
        {
            Array.Sort(_students);
        }

        public void Sort(IComparer comperer)
        {
            Array.Sort(_students, comperer);
        }

        public IEnumerator GetEnumerator()
        {
            return _students.GetEnumerator();
        }
    }
}
