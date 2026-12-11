using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exercise_areaOftriangle
{
    internal class Program
    {
        static void Main(string[] args)
        {


            
            int width = readInputandshowMessages("Please Enter width : ");
            int height = readInputandshowMessages("Please Enter height : ");

            double result = calculateArea(width, height);

            Console.WriteLine($" The area of triangle is {result} ");
        }


        // returns double, and divide by 2.0 not 2
        // because int / int in C# is integer division, it throws away the decimals : (5 * 3) / 2 = 7, not 7.5
        // dividing by 2.0 (a double) makes the whole calculation a double, so 15 / 2.0 = 7.5
        static double calculateArea(int x, int y)
        {
            
            return (x * y) / 2.0;

        }

        static int readInputandshowMessages (string messages)
        {
            Console.Write(messages); 
            return Convert.ToInt32(Console.ReadLine());
        }
    }
}
