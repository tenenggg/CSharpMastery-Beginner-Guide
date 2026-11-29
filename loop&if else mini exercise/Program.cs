using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace loop_if_else_mini_exercise
{
    internal class Program
    {
        static void Main(string[] args)
        {


            int answer = 1;          // int need to be initialize, because we use it immediately after this in conditions,  if not it will be error
           
           

            Console.Write("enter the first number : ");
            int number1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("enter the second number : ");
            int number2 = Convert.ToInt32(Console.ReadLine());


            int actualAnswer = number1 * number2;

            while( answer != actualAnswer)
            {
               
                Console.Write("enter the multiply of both 2 number : ");
                answer = Convert.ToInt32(Console.ReadLine());                           // determine whether it loops or not


                if (actualAnswer != answer)
                {
                    Console.WriteLine(" wrong please try again ");
                }
            }

            Console.WriteLine("correct ! great job");


            // in for loop it will be " for (int i = 0; answer != actualAnswer; i++) "
            // also in while loop we can't directly declare, assign  a variable like for loop
            // but still can do expressions like operators, comparisons and method calls.



            /* uncomment to try
             
              
                Console.WriteLine(" enter the number of loop u want:  ");
                int times = Convert.ToInt32(Console.ReadLine());


                string [] texts = new string[times];
        
                for (int i = 0 ; i < times; i++){

                    Console.WriteLine($" what text for number {i} : ");
                    texts[i] = Console.ReadLine();
            
                } 


                foreach (string  x in texts){

                    Console.WriteLine($" the text is {x} ");

            
                }

            */


        }
    }
}
