using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stringEqualsFunction
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string message1 = "Hello";
            string message2 = "Hello";


            if (message1.Equals(message2)){                 

                Console.WriteLine("same bro");
            }

            else
            {
                Console.WriteLine("not same bro");
            }





            Console.WriteLine("enter your name : ");
            string name = Console.ReadLine();


            if ( !name.Equals(string.Empty))               
            {

                Console.WriteLine($"Your name is {name}");
            }

            else
            {
                Console.WriteLine(" invalid name input ");
            }



            // for string, == and .Equals() BOTH compare the text (the value), not the memory address
            // because C# overloads == for string so it checks the characters, so "Hello" == "Hello" is true
            // the difference only shows when one side is NOT typed as string, like object :
            //      object a = new string("Hello".ToCharArray());
            //      object b = new string("Hello".ToCharArray());
            //      a == b          -> false, because for object, == compares the reference (memory address)
            //      a.Equals(b)     -> true,  because Equals is virtual, so string's version runs and compares the text

            // so why still practise .Equals()?
            // it lets you choose how to compare, like ignoring upper/lower case :
            //      name.Equals("imam", StringComparison.OrdinalIgnoreCase)
            // but careful, name.Equals(...) crashes if name is null, while == does not
            // string.Equals(a, b) is the safe version that works even if a is null

            // also if you are using .Equals for a single character we need to do .Equals(' ') while for string is .Equal(" ")

            



        }
    }
}
