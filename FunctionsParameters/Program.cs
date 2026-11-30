using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FunctionsParameters
{
    internal class Program
    {
        static void Main(string[] args)
        {


            string name = ReadStr("Enter your name");           // passing a string parameter while processing input
            int num1 = ReadInt("Enter number 1");
            int num2 = ReadInt("Enter number 2");

            Console.WriteLine($" Your name is {name} ");
            Console.WriteLine(Add(num1, num2));             // pasing 2 integer parameter  to calculate

        }



        // function to read string input
        static string ReadStr(string message)
        {
            Console.Write($"{message} : ");
            return Console.ReadLine();                           // if u see this line and at main() u can see it actually is
                                                                 // "string name = Console.Readline()" which is the normal way to receive input, 
                                                                 // instead we separate it to a function
        }

        // function to read number input and output message
        static int ReadInt(string message)
        {
            Console.Write($"{message} : ");
            return Convert.ToInt32(Console.ReadLine());
        }


        // function to add 2 numbers
        static int Add(int a, int b)
        {
            return a + b;
        }




        /*
            // you can also get input by separating it like this :



                public static void Main(string[] args) {

                    Console.Write( returnname());
        
                }

                static string returnname(){

                    Console.Write(" your name is :");
                    string name = Console.ReadLine();
        
                    return name;
                }
         
         // but the variable name wont exist in main()



        */





    }
}
