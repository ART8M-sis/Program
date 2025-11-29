using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Program.PR1;
using Program.PR2;
using Program.PR3;

namespace Program
{
    internal class Program
    {
        static void Main(string[] args)
        {


            //1
            //// Тестування функціоналу
            //int[] testArray = { 1, 2, 3, 4, 5 };
            //MyArray myArray = new MyArray(testArray);
            //
            //// Виклик методу Show() без повідомлення
            //Console.WriteLine("Виклик методу Show():");
            //myArray.Show();
            //
            //Console.WriteLine();
            //
            //// Виклик методу Show(string info) з повідомленням
            //Console.WriteLine("Виклик методу Show(string info):");
            //myArray.Show("Тестове повідомлення");
            //
            //Console.ReadLine();
            //2
            //int[] testArray1 = { 12, 45, 7, 23, 56, 89, 3, 17 };
            //MyArray1 myArray1 = new MyArray1(testArray1);
            //
            //myArray1.Show();
            //Console.WriteLine();
            //myArray1.Show("Тестові дані");
            //
            //Console.WriteLine();
            //Console.WriteLine($"Максимальний елемент: {myArray1.Max()}");
            //Console.WriteLine($"Мінімальний елемент: {myArray1.Min()}");
            //Console.WriteLine($"Середнє арифметичне: {myArray1.Avg()}");
            //Console.Write("Чи є у списку число: ");
            //int num = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine(myArray1.Search(num));
            //3
            int[] testArray2 = { 12, 45, 7, 23, 56, 89, 3, 17 };
            MyArray2 myArray2 = new MyArray2(testArray2);

            myArray2.Show();
            Console.WriteLine();

            MyArray2 arrayAsc = new MyArray2(testArray2);
            arrayAsc.SortAsc();
            arrayAsc.Show("Відсортовано за зростанням");
            Console.WriteLine();

            MyArray2 arrayDesc = new MyArray2(testArray2);
            arrayDesc.SortDesc();
            arrayDesc.Show("Відсортовано за спаданням");
            Console.WriteLine();

            MyArray2 arrayParam1 = new MyArray2(testArray2);
            arrayParam1.SortByParam(true);
            arrayParam1.Show("Параметричне сортування (isAsc = true)");

            MyArray2 arrayParam2 = new MyArray2(testArray2);
            arrayParam2.SortByParam(false);
            arrayParam2.Show("Параметричне сортування (isAsc = false)");
            Console.WriteLine();


























            //            Student[] students =
            //{
            //    new Student()
            //    {
            //        Id = 1,
            //        Name = "Lev",
            //        BirthDate = new DateTime(2009, 12, 27)
            //    },
            //    new Student()
            //    {
            //        Id = 2,
            //        Name = "Vladyslav",
            //        BirthDate = new DateTime(2008, 12, 27)
            //    },
            //    new Student()
            //    {
            //        Id = 3,
            //        Name = "Mykyta",
            //        BirthDate = new DateTime(2004, 3, 1)
            //    },
            //    new Student()
            //    {
            //        Id = 4,
            //        Name = "Dmytro",
            //        BirthDate = new DateTime(2007, 08, 15)
            //    }
            //};

            //            Auditory auditory = new Auditory("21", students);

            //            foreach(Student student in auditory)
            //            {
            //                Console.WriteLine(student);
            //            }

            //IResercher resercher = new Mathematician();

            //resercher.Investigate();
            //resercher.Invent();
        }

    }
}
