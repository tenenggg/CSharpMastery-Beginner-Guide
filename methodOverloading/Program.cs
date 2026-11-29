using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace methodOverloading
{
    internal class Program
    {

        // method overloading : same function name, but different parameters (the amount, the type, or the order)
        // C# decides which one to run based on what you pass in. the "name + parameters" together is called the signature

        static int Add(int a, int b)                    // version 1 : 2 ints
        {
            return a + b;
        }

        static int Add(int a, int b, int c)             // version 2 : different amount of parameters
        {
            return a + b + c;
        }

        static double Add(double a, double b)           // version 3 : different type of parameters
        {
            return a + b;
        }

        static string Add(string a, string b)           // version 4 : different type again, this one joins text
        {
            return a + " " + b;
        }


        // this is NOT allowed, only the return type is different, the signature is still Add(int, int)
        // so the compiler cant know which one you want when you call Add(1, 2)

        // static double Add(int a, int b)
        // {
        //     return a + b;
        // }



        static void Main(string[] args)
        {

            Console.WriteLine(Add(2, 3));                   // version 1  -> 5
            Console.WriteLine(Add(1, 2, 3));                // version 2  -> 6
            Console.WriteLine(Add(2.5, 3.5));               // version 3  -> 6
            Console.WriteLine(Add("hello", "world"));       // version 4  -> hello world


            // what if there is no exact match? C# looks for the closest one using implicit conversion
            Console.WriteLine(Add(5, 3.5));                 // int and double, no exact match, 5 becomes 5.0 so version 3 runs -> 8.5


            // you already use overloading everywhere, Console.WriteLine itself has many versions
            // (one for string, one for int, one for double, one for bool ...) thats why you can throw anything inside it
        }


        // overloading vs optional parameters : both can give you "call it in different ways"
        // overloading is better when the logic is really different for each version
        // optional parameters is better when its the same logic and you just want a default value

        // overloading works the same for class methods and constructors (look at the ClassConstructors folder)
    }
}
