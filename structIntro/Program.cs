using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace structIntro
{
    internal class Program
    {

        // A struct groups related data into a single value type
        struct game
        {

            public string name;                           // these are called struct fields, or struct variables (if it were class, then it is class fields/variable)
            public string company;
            public int age;
            public string country;


            // Constructor sets all fields at once instead of assigning each field manually outside
            public game(string name , string company, int age, string country)
            {
                this.name = name;                    // left = from class field
                this.age = age;                      // right = parameter passed in, which u pass at main when calling the constructor
                this.company = company;
                this.country = country;

            }

        }



        static void Main(string[] args)
        {

            game game1;                                               // declare the variable game1, whose type is struct(game)
            game1 = new game("apex", "ea", 10, "netherland");         // call the constructor to create an instance of game with values, and assign it to the variable game1

            Console.WriteLine($" the {game1.name} is from {game1.country} and built from company {game1.company} and been here for {game1.age}");

        }







        // new game (,,,)   is creating and instance of that struct/class which is the way we wanna insert values
        // u can also put it at functions and return it, rather than at main
    }
}
