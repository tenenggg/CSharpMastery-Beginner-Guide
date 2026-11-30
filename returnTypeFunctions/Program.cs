using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace returnTypeFunctions
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // in returnType functions we can't return Console.Write
            // because console write actually returns void, so when ur return type function received void value
            // and tried to return into any data type like string or int   it will trigger error " cannot convert type 'void' to that data type"




              
            Console.Title = ReturnName();               // Console.Title is method to change the console terminal name.
                                                        // assigning the function return values to the new console terminal name
                                                        // which the function return string "Imam"


            PrintIntroduction();
            
            
            




            int[] numbers = new int[3];

            for (int i=0; i < 3; i++)
            {
                numbers[i] = ReturnNumberFromConsole();

            }


            foreach ( int x in numbers)
            {
                Console.Write($" {x} ");
            }
        }





        static string ReturnName()            // not having void is what make it can return something
        {
            return "Imam";
        }


       

        static void PrintIntroduction()
        {
            string name = ReturnName();
            int age = ReturnAge();
            string output = ($" My name is {name}  and my Age is {age}");
            Console.WriteLine(output);
        }


        static int ReturnAge()
        {
            return 23;
        }



        static int ReturnNumberFromConsole()
        {
            Console.Write(" Enter a number: ");
            return Convert.ToInt32(Console.ReadLine());
            
        }


        //   you can also return array like this in a function        return new int[] { 1,2,3 };     instead of assigning the array to a variable and return it,
        //                                                                                            and call the function and assign it to a new variable at main 



        /*
            the goal of functions is to make them do as little things as possible
            if there are 2 or more different things  doing a function
            the separate it

            because if we wanna reuse it, a certain calculation, and it involves 2 calculation,
            then we can't use it

            an example is the function PrintIntroduction (), u can separate it to 3 function actually, which is for name, age and output
            and i did that, which i call other functions to get the name and age
            if not, in the future, if you bundled up all of it into 1 functions, you can't get the name and age only





            void functions (Do something)  : Use when the method just performs an action (printing, saving, updating state) and the caller doesn't need any result back.
            Return type (Give something)   : Use when the method calculates, fetches, or checks something that the caller needs to store, print, or use in later logic.
            Rule of thumb                  : If the next line of code needs an answer from the method, use a return type; otherwise, use void.


        */
    }
}
