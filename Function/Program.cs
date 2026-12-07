using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Function
{

    // function is also commonly called "method" 


    class Test                           // this is a class
    {
        public static void something()        // and if you wanna call a function that is not static, then u need to create an instance of the class, see the example at Main() function 
        {
            Console.WriteLine("something");
        }
    } 
    




    
    class Program              // this is the main class  cause Main() is here
    {
        static void Main()           // Main() is what matters the most, it needs this to run anything, and also are case sensitive
        {

            WelcomeMessage();         // calling from same class (Program)
            Test.something();         // calling from other class (Test)
            
            // Test test = new Test();
            // test.something()                          // if u wanna call from function that is not static, u create an instances from the class 
                                                         // if function something isnt static, u would create an instance of the class like this to use it

        }


        static void WelcomeMessage()           // static means we can access it anywhere and everywhere, without needing to create an instances
        {
            Console.WriteLine("welcome imam");

        }
    }
}
