using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassFields
{
    internal class Program
    {
        // ===== ENCAPSULATION (1st pillar of OOP) =====
        // what we are doing in this file has a name : ENCAPSULATION
        // encapsulation = hide the data (private fields) and only let outside code touch it
        // through methods that the class controls (SetName, SetAge, getName, getAge)
        //
        // why bother?
        // 1. protect the data : Main cant do person.age = -500 anymore, SetAge() checks it first
        // 2. one place for the rules : the validation is written once inside the class, not everywhere in Main
        // 3. freedom to change : later you can change how name/age are stored inside, and Main doesnt need to change
        //
        // get and set functions to restrict updating class fields
        // so u need to use get and set method to change the class fields
        // but class field is still accessible if in the same class
        // (next file ClassProperties does the same encapsulation, but the cleaner C# way)
        class Person
        {
            private string name;          // private only blocks code outside the class. 
            private int age;              // the constructor method like SetName are inside the class, so they still can assign em fields.     
                                          // so from outside(Main) you need to use constructor or methods to change the fields   


            public Person(string name, int age)       // constructor    
            {
                this.name = name;
                this.age = age;
            }


            public void SetName(string name)      // set class method, is actually a normal methods/function, thats why they have the same format
            {
                if (!string.IsNullOrEmpty(name))
                {
                    this.name = name;
                }
                else
                {
                    this.name = "Invalid Name";
                }
            }
            public void SetAge(int age)
            {
                this.age = (age > 0 && age < 150) ? (age) : -1;          // instead of if else, we use conditional or tertiary operator
            }





            public string getName()                 // get class method
            {
                return name;
            }
            public int getAge()
            {
                return age;
            }










            public string ReturnDetails()             // class method        
            {
                return ($" My name is {name} and are {age} years old");
            }

        }




        static void Main(string[] args)
        {

            Person person = new Person("Aba", 23);          // calls the  constructor to create object and assign the fields

            // line above is originally like this 
            // Person person;                               declares an empty variable
            // person = new Person("Aba", 23c)              creates an object and calls the constructor and assign values to the field

            Console.WriteLine(person.ReturnDetails());       // use class method to print



            // person.name("imam)                            // can't anymore since the class fields is private, will be error


            person.SetName("");                              // using set method to change class fields to invalid value
            person.SetAge(200);

            Console.WriteLine(person.ReturnDetails());                                                         // use class method to print
            Console.WriteLine($" My name is  {person.getName()} and am {person.getAge()} years old ");         // use get class method to print 
        }

    }



    // you can also use arrow method functions that can skipp a lot of lines like :

    //  public int getAge () => age;
    // and you dont have to put curly braces or return, to return the value


    // and remember the syntax for
    // creating class/struct              :              class/struct Person  
    // creating class fields/variable     :              public string variableName
    // creating class constructor         :              public Person (string name, int age)
    // creating class method/function     :              public string/int/void  funcName (parameters)

    // wondering why set needs parameters while get and some class doesnt?
    // if you need to change the value then it needs parameter
    // if you only need to read and return, then it doesnt


    // ENCAPSULATION recap for this file :
    // private fields      -> the data is hidden          (private string name;)
    // public set methods  -> controlled way to change it  (SetName with validation)
    // public get methods  -> controlled way to read it    (getName)
    // in other languages like Java this getX()/setX() style is the normal way,
    // but C# has a shorter way to write the same thing, called properties (see ClassProperties)
}
