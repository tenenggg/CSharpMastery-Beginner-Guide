using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace namedParameters
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string nameInput = "Imam";
            int ageInput = 23;
            string addressInput = "kuala lumpur";


            PrintDetails(address: addressInput,              // if these were to pass normally, it would be error, because of orders, but with this method, 
                         name: nameInput,                    // we can ignore the orders
                         age: ageInput);                     // this is called named parameters  

        }

        // address : addressInput  this is actually means "put addressInput into the address parameter"
        // which the name on the left(address) must match the function parameters that u declared
        // while the name on the right(addressInput) must match the main() variable type 

        // so it can also be
        /*
            PrintDetails(
            address: addressInput,              // variable from Main() -> matches `string address`
            name: "Imam",                       // literal string -> matches `string name`
            age: 20 + 3                         // expression -> matches `int age`
            );

        */



        static void PrintDetails( string name, int age, string address)
        {

            Console.WriteLine($" you name is {name}, your age is {age}, and your adddress is {address}");
        }
    }
}
