using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program.PR1
{
    public class MyArray : IOutput
    {
        private int[] array;

        // Конструктор масиву
        public MyArray(int[] arr)
        {
            array = arr;
        }

        // Метод для відображення елементів масиву
        public void Show()
        {
            Console.WriteLine("Елементи масиву:");
            foreach (int element in array)
            {
                Console.Write(element + " ");
            }
            Console.WriteLine();
        }

        // Метод для відображення елементів масиву з повідомленням
        public void Show(string info)
        {
            Console.WriteLine($"Інформаційне повідомлення: {info}");
            Console.WriteLine("Елементи масиву:");
            foreach (int element in array)
            {
                Console.Write(element + " ");
            }
            Console.WriteLine();
        }
    }
}
