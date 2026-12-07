using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace referenceParameter
{
    internal class Program
    {

        static void Main(string[] args) 
        {

            int num = 10;                             // unlike out parameter, we must initialize value cause it will be passed to the function, if you
            string name = "Imam";                     // must initialize, because the method/function can read the existing value, if not, will cause error  
            Assign(ref num, ref name);                // ref needs an already-initialized variable, so inline declaration isnt possible



            Console.WriteLine(num);                  // the value has changed
            Console.WriteLine(name);        
        }

        static void Assign(ref int num, ref string name)
        {
            Console.WriteLine(num);                  // ref lets you read the existing value (out would error here)
            Console.WriteLine(name);
            num = 20;                                // unlike out parameter, we arent required to assign, do or not it will not cause errors
            name = "Imamuddin"; 
        }



        /*

                                                                                 ref	            out
                    ---------------------------------------------------------------------------------------------
                    Variable must be initialized before the call	             Yes	             No
                    Method must assign a value before returning	                  No	             Yes
                    Intent	                                                Read and modify	      Output only

                   
                    out: the variable is passed (its memory location but the compiler treats it as empty/unassigned, so you can't read it until you assign it.), 
                    the old value is hidden, and you must assign it.

                    ref: the variable is passed (its memory location and compiler treats it as already holding a valid value, so you can read it right away.), 
                    the old value is visible, and assigning is optional.


        */
    }
}
