using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Program.PR1;
using Program.PR2;

namespace Program.PR3
{
    public class MyArray2 : IOutput, ISort
    {
        private int[] array;

        // Конструктор масиву
        public MyArray2(int[] arr)
        {
            array = new int[arr.Length];
            Array.Copy(arr, array, arr.Length);
        }

        // Реалізація методів IOutput
        public void Show()
        {
            Console.WriteLine("Елементи масиву:");
            foreach (var element in array)
            {
                Console.Write(element + " ");
            }
            Console.WriteLine();
        }

        public void Show(string info)
        {
            Console.WriteLine($"Інформаційне повідомлення: {info}");
            Console.WriteLine("Елементи масиву:");
            foreach (var element in array)
            {
                Console.Write(element + " ");
            }
            Console.WriteLine();
        }

        // Реалізація методів ISort
        public void SortAsc()
        {
            Array.Sort(array);
        }

        public void SortDesc()
        {
            Array.Sort(array);
            Array.Reverse(array);
        }

        public void SortByParam(bool isAsc)
        {
            if (isAsc)
                SortAsc();
            else
                SortDesc();
        }
    }
}
