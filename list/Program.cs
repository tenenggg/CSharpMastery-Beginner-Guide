using System;
using System.Collections.Generic;    // list import, important to use dictionary and list
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace list
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<int> listNum   = new List<int>();                 // List<VariableType> VariableName = new List<VariableType>();     the format,            also array,list,dictionary is an object


            // you can also initialize list like array which {} after above to insert own value
            // listNum.       if you type this, the lists of method will appear, and you can check each one with its description

            // list is dynamic unlike array is fixed at creation, but still can be change after creation
            // so list is more flexible, u dont need to declare its length and size, unlike array you MUST declare it at creation



            for (int i = 0; i < 3; i++)                                    // ask user input 3 times to fill the list
            {

                Console.Write("Enter a number : ");
                int num = Convert.ToInt32(Console.ReadLine());

                listNum.Add(num);                                         // Add is use to adds to the end of the list ,          you can just type any variable and write . and see what that datatype's methods are
            }




            // displaying current list
            for (int i = 0; i < listNum.Count; i++)                       // in list we dont have length, so we use count instead
            {
                Console.Write($" {listNum[i]} ");
            }
            Console.WriteLine("\n");
                




            // removing and displaying current list
            listNum.RemoveAt(2);                                          // one of the methods, removing value at index 2


            foreach( int x in listNum)                                    // or we can just use foreach loop instead of above
            {
                Console.Write($" {x} ");
            }








            // adding and displaying current list
            listNum.Add(3);                                               // adding 3 to the list
            Console.WriteLine("\n");


            foreach (int x in listNum)
            {
                Console.Write($" {x} ");
            }







        }
    }
}
