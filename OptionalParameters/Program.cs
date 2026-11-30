using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptionalParameters
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int result = Add(5);
            Console.WriteLine(result);

            PrintName("Imam");

        }

        static void PrintName(string name = "Joe")    // optional parameter that will insert Joe if there's no parameter passed, but if there is then it will override Jpe
        {
            Console.WriteLine($" My name is {name} ");
        }


        static int Add(int a, int b = default)       // since b isnt passed by main, it will default to default value which is 0
        {                                            // or just == 0, which to the default value of that data type if you knew, like 0 for int
                                                     // just use default easier
            return a + b;
        }
    }
}
