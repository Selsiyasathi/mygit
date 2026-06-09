using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication6
{
    class Program
    {
        static void Main(string[] args)
        {
             Console.WriteLine("enter your age");
           int age = int.Parse(Console.ReadLine());
            if (age >= 18)
            {
               Console.WriteLine("can vote");
             }
            

            else
            {
                Console.WriteLine("can not vote");
            }
            Console.WriteLine("enter your age");
            int Age= int.Parse(Console.ReadLine());
            if (age >= 18 && age < 100)
            {
              Console.WriteLine("can vote");
            }
            else if (age < 18 && age > 0)
            {
                Console.WriteLine("can not vote");
            }
            else
            {
                Console.WriteLine("invalid age");
            }
            Console.WriteLine("enter your mark");
            int mark = int.Parse(Console.ReadLine());
            if (mark > 90 && mark <= 100)
            {
                Console.WriteLine("a");
            }
            else if (mark > 80 && mark < 90)
            {
                Console.WriteLine("b");
            }
            else if (mark > 70 && mark <= 80)
            {
                Console.WriteLine("c");
            }
            else if (mark > 50 && mark <= 70)
            {
                Console.WriteLine("d");
            }
            else if (mark > 35 && mark <= 50)
            {
                Console.WriteLine("e");
            }
            else if (mark > 35 && mark <= 0)
            {
                Console.WriteLine("f");
            }
            else
            {

                Console.WriteLine("invalid Mark");
            }
            













        }
    }
 }
