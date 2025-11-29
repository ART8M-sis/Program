using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Program.PR1;

namespace Program.PR2
{
    public class MyArray1 : IOutput, IMath
    {
        private int[] array;

        // Конструктор масиву
        public MyArray1(int[] arr)
        {
            array = arr;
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

        // Реалізація методів IMath
        public int Max()
        {
            if (array.Length == 0)
                throw new InvalidOperationException("Масив порожній");

            int max = array[0];
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] > max)
                    max = array[i];
            }
            return max;
        }

        public int Min()
        {
            if (array.Length == 0)
                throw new InvalidOperationException("Масив порожній");

            int min = array[0];
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] < min)
                    min = array[i];
            }
            return min;
        }

        public float Avg()
        {
            if (array.Length == 0)
                throw new InvalidOperationException("Масив порожній");

            int sum = 0;
            foreach (int element in array)
            {
                sum += element;
            }
            return (float)sum / array.Length;
        }

        public bool Search(int valueToSearch)
        {
            foreach (int element in array)
            {
                if (element == valueToSearch)
                    return true;
            }
            return false;
        }
    }
}
