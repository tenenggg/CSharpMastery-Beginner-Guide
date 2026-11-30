using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace arraysorting
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // ascending order solutions

            int[] numbers = new int[] { 4, 19, 2, 22, 9,1 };



            //  Array.Sort(numbers);                               // easiest way is using method to sort the orders of number of array  




            // manual method, bubble method, compare before and after sequence and switch it, so that it doesnt leave redundant in those array values
            bool needswap = true;
            int[] numbers2 = new int[numbers.Length];

            for (int i=0; i < numbers.Length; i++)               
            {
                numbers2[i] = numbers[i];                      // clone it first, create another array to have the same value
            }

             
            foreach(int x in numbers2)                         // checks if it the same
            {
                Console.Write($" {x} ");
            }
            Console.WriteLine();

            foreach(int x in numbers)
            {
                Console.Write($" {x} ");
            }
            Console.WriteLine("\n");





            while (needswap)
            {
                needswap = false;                                        // so that if nothing makes it true, nothing will change


                for (int i = 0; i < numbers2.Length-1; i++)             // -1 because the last comparison is at position 4 and 5, which u dont need to check the last position for before
                {
                    if (numbers2[i] > numbers2[i + 1])
                    {
                        int swap = numbers2[i];                           // assigning first value to swap
                        numbers2[i] = numbers2[i + 1];                    // assigning second value to first value       
                        numbers2[i+1] = swap;                             // assigning swap to second value

                        needswap = true;                                  // so it will force to loop again until it doesnt find anything that not in ascending order for every value, if it doesnt finds it then it will not force loop
                    }

                }
                

            }




            // print those to see if it works
            foreach ( int x in numbers2 )
            {
                Console.Write($" {x} ");
            }






            // if wanna descending order, jsut change the " if (numbers2[i] > numbers2[i + 1]) "  to " < "



        }
    }
}
