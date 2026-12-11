using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace exercise_sumOfIntArray
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int[] numbers = new int[]
            {
                1,2,3,4,5
            };


            int result = SumOfNumbers(numbers);





            // check the array length, not the result
            // an empty array sums to 0 (not -1), so "result > -1" was always true and never caught the empty case
            if (numbers.Length > 0)
            {
                Console.WriteLine($" the total is : {result}");
            }

            else
            {
                Console.WriteLine(" cannot add up an empty array ");
            }

        }


        static int SumOfNumbers( int[] numbers2)
        {

            int total = 0;
            
            for (int i = 0; i < numbers2.Length; i++)    // or foreach like above
            { 
                total += numbers2[i];
            }            

            return total;

            /*  
                  foreach( int x in numbers2)
                  {
                      total += x;
                  }
            */

        }
    }
}
