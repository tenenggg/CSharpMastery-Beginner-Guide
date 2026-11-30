using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace conditional_operator
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // ( condition ) ? true : false
            // this is conditional operator and can be used instead of if else for shorter code 

            int age = -10;

            string result = age >= 10 ? "Valid" : "Invalid";                   // if true valid assigned to result, if false invalid assign to result
            Console.WriteLine(result);






            // c# also have null coalescing operator which look the same as conditional operator
            // but actually checks for null only  instead of truth and false

            string name = "imam";                     // if u change it to Null it will print Guest
            name  = name ?? "Guest";                  // if not null assign name to name, if null assign guest to name

            // or you can just write name ??= "Guest" for shorter, but some version of c# can't compile this
            

            Console.WriteLine(name);

            // also this method can be used on all data type unlike isNotNullorEmpty, can only be used on strings
            // also sometimes devs only want to checks on null only, so they use coalescing operator
            // or devs want to checks out value other than string





            /*

                Quick Rule of Thumb

                Checking null?                                         Use ??.
                Checking null or ""?                                   Use !string.IsNullOrEmpty(...) (often inside a ternary ? : or an if).
                Checking any other true/false condition?               Use the ternary operator ? : (or a regular if / else if the logic gets long or hard to read).
            
            
            */

        }
    }
}
