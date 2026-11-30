using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace outParameter_SIMPLER_
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int num2;                                 // int num;  can also declare first if u dont wanna do inline declaration


            changenumusingOut(out num2);              // or inline: ChangeNumUsingOut(out int num2);
            Console.WriteLine(num2);                  // display what value it receive at the void function     
        }

        static void changenumusingOut(out int num)
        {
             // Console.Write(num)                          // try uncomment and u see compile error
             num = 20;                                      // for out parameter, assignation is a MUST (on every code path), if not it will be error, and it must before u display it
            Console.WriteLine(num);           
        }
    }
}
