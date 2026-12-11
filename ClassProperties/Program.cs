using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassProperties
{


    // ===== ENCAPSULATION, the C# way =====
    // this is the SAME encapsulation as ClassFields (private field + controlled access)
    // but instead of writing SetName()/getName() methods ourselves, we use a property
    // the field is still private and hidden, the property is the "gate" that checks the value before letting it in
    //
    // Properties are the easier way to implement get/set.
    // You make a private field (name, age) and expose it through a public property method
    // and that property will call the get set which calls the fields
    // property dont have the same format as method/function or constructors
    // isntead its following  class field format but with {} 
    // but under the hood it's actually methods. The compiler turns:
    //      get  -> get_Name()
    //      set  -> set_Name(value)
    // That's why you can put logic (validation, etc.) inside get/set.
    internal class Program
    {
        class Person {

            private string name;
            private int age;


            public Person (string name, int age)
            {
                Name = name;                 //  Assign to the properties (Name, Age) and not directly to fields(this.name) anymore
                Age = age;                   //  cause now it goes through property first then the property will call class fields,
                                             //  unlike before, it goes directly to class fields, when u arent using property, and only using normal getset method
            }




            // Auto-implemented properties: the compiler creates a hidden private backing field for you
            // so you don't declare name/age yourself.
            // Use this when get/set need no extra logic like below, so you dont need to write longer get/set
            // (no validation, no transformation). Just a plain read and write. Example :

            // public string name {get; set;}
            // public    int age {get; set;}


            public string Name
            {
                get
                {
                    return name;
                }

                set
                {
                    name = (!string.IsNullOrEmpty(value))   ?    (value) : ("Invalid Input") ;
                }
            }

            public int Age
            {
                get
                {
                    return age;
                }

                set
                {
                    age = ( value > 0 && value < 150)   ?   (value) : (-1) ;
                    
                }
            }

            // `value` = the implicit parameter of set. It holds the data being assigned to the property.
            // It's a keyword only inside set, so outside of it `value` is just a normal word.

            // u can also make arrow functions to save more lines : 

            // public string Name { get => name; set => name = value; }
            // public int Age { get => age; set => age = value; }
            // or you dont have to make all arrow, and some of it arrows, to gain maximum cleanition








            public string ReturnDetails()                    
            {                                            
                return ($" My name is {name} and am {age} years old");
            }

        }


        static void Main(string[] args)
        {

            Person person = new Person("aba", 33);
            Console.WriteLine(person.ReturnDetails());

            person.Name = "";              // Properties let you use it like a normal variable. You're not touching the field directly,
            person.Age = 500;              // you're going through the property, and assigning to it calls the set method (value = "")

            Console.WriteLine(person.ReturnDetails());
            Console.WriteLine($" My name is {person.Name} and am {person.Age} years old");

            // and how did property knows  whether to call set or get? when u just write the Name or Age?
            // the compiler itself determine it, it look at how u use the property in that line :

            // - assigned to it (left side of =)  → set
            // - used as a value (reading it)     → get
            // - person.Age++ or += does both: get first, then set


            // more encapsulation tools with properties :
            //
            // public string Name { get; private set; }     -> anyone can READ, but only code inside the class can CHANGE it
            //                                                 (good for things like an ID that outsiders should never edit)
            //
            // public string Name { get; }                   -> read only, can only be set in the constructor, then never again
            //
            // private readonly int id;                      -> readonly field, same idea but for a field :
            //                                                  set once in the constructor, after that even the class cant change it
            //
            // rule : give outsiders the LEAST access they need, if they only need to read it, dont give them set

        }



    }
}
