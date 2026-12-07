using System;
using System.Collections.Generic;          // dictionary import, important to use dictionary and list
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.XPath;

namespace Dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {

            

            Dictionary<int, string> names = new Dictionary<int, string>               // Dictionary format is almost the same as list, but have 2 data type
            {

                //KeyValuePair  , all the keys need to be unique, for value its okey, if the keys aren't unique, runtime error  
                { 1, "Aba"},
                { 2, "Test"},
                { 3, "Test"}
            };





            // for loop ways to print the dictionary
            for (int i = 0; i < names.Count; i++)                                 // again, same like list we dont have length, so use count instead
            {
                KeyValuePair<int, string> pair = names.ElementAt(i);              // retrieving the keyvalue pair using Elementat and assign it to a variable 
                Console.WriteLine($" {pair.Key} - {pair.Value}"); 
            }

            Console.WriteLine();




            // foreach loop ways to print the dictionary
            foreach (KeyValuePair<int, string> x in names)                           // the format 
            {   
                Console.WriteLine($" {x.Key} - {x.Value} ");

            }


            //  KeyValuePair <int,string> variable is the format to grab one entry of a time, a single key and pair value (NOT THE WHOLE COLLECTION OF DICTIONARY)
            //  and assigning a single dictionary key and pair value  at a time by using elementat(i)    (dictionaryVariable.ElementAt(i))
            //  realise why foreach didnt need elementat? because foreach automatically steps through the dictionary one KeyValuePair at a time for you,
            //  whereas a for loop only gives you a number (i = 0, 1, 2...) and needs ElementAt(i) to fetch the item at that index.











            // try to find value from key by using trygetvalue, and changing it, and puttig ifelse to prevent exceptions
            // uncomment to see it runs
            /*
              
             
                Dictionary<string, string> teachers = new Dictionary<string, string>
                {
                    {"Math", "Aba" },
                    { "Science", "Test"}
                };



                if (teachers.TryGetValue("Math", out string teacher))           // trygetvalue is a dictionary method to looks up a key in a dictionary in one step, it returns true and puts the value in an out variable if found, or returns false (with a default value) without crashing if the key is missing.
                {
                    Console.WriteLine(teacher);
                    teachers["Math"] = "Joe";                                    // change the value for Math
                }

                else
                {
                    Console.WriteLine(" output not found ");
                }


                if (teachers.ContainsKey("Math"))                               // removing the key value pair and adding ifs to prevent exceptions
                {
                    teachers.Remove("Math");
                }
                else
                {
                    Console.WriteLine(" key not found");
                }

            */
        }
    }
}
