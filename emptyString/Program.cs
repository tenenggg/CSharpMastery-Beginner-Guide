using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace emptyString
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // string.Empty is the same as ""  (a string with nothing inside, length 0)
            // it is NOT the same as :
            //      string name;          -> not assigned yet, the compiler wont even let you use it (and a class field would be null)
            //      string name = " ";    -> this is a space, its length is 1, so its not empty
            // so the reason why we use this is because we want to have a more readibility or representative look to other reader
            // and we can also accidently  leave or add extra space on the assignment "   "
            // we also need an assignemnt to make expression to be used as conditions;


            
                Console.WriteLine("enter your name");
                string name = Console.ReadLine();


                if (name != string.Empty)                   
                {

                    Console.WriteLine($"your name is {name}");

                }

                else
                {
                    Console.WriteLine("Your Input is Empty");
                }

            
        }
    }
}
