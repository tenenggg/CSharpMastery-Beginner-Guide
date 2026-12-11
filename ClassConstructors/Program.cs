using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassConstructors
{
    internal class Program
    {
        class Person
        {
            public string name;
            public int age;


            // 1. default constructor / parameterless constructor : no parameters
            // if you dont write ANY constructor, C# gives the class a hidden empty one for free       public Person (){}
            // which means if u write Person person = new Person() , the variable will default to its default value if there are no value inserted
            // but the moment you write any constructor yourself, that free one disappears, and u can create new only for that constructor u did
            // so if you still want new Person() to work, you have to write it yourself like this

            // and also parameterless constructor, doesnt give u get and set, so if the fields are private, u still need get and set
            public Person()
            {

            }
            // but the default value for these are string = null, int = 0
            // which can be confusing as 0 is a valid data
            // so we create our own valid value, which is :

            /*
                public Person()
                {
                    name = "Unknown";
                    age = -1
                }
            */




            // 2. constructor with 1 parameter
            // : this(...) means "call another constructor in this same class first", its called constructor chaining
            // this way we dont repeat the same assignment code in every constructor
            // the chained one (constructor 3) runs FIRST, then the body of this one runs after
            public Person(string name) : this(name, -1)
            {
            }


            // 3. constructor with all the parameters, the main one that really assigns the fields
            public Person(string name, int age)
            {
                this.name = name;
                this.age = age;
            }


            // override ToString: changes what prints when you Console.WriteLine the object
            // if u dont write this override method/function it just default to prints the class name
            // without override: "ClassConstructors.Program+Person"
            // with override:    "Bom, 23"
            public override string ToString()
            {
                return ($"{name}, {age}");
            }
        }



        static void Main(string[] args)
        {

            Person p1 = new Person();                   // runs constructor 1
            Console.WriteLine(p1);
            Console.WriteLine();


            Person p2 = new Person("Aba");              // runs constructor 3 first (because of this(...)), then constructor 2
            Console.WriteLine(p2);
            Console.WriteLine();


            Person p3 = new Person("Imam", 23);         // runs constructor 3 only
            Console.WriteLine(p3);
            Console.WriteLine();


            // object initializer : runs the empty constructor first which assign it to default value,
            // then assigns the class fields one by one
            // only works if the fields are public (or properties with public set)
            Person p4 = new Person() 
            { 
                name = "Bom", 
                age = 23 
            };
            Console.WriteLine(p4);

        }


        // constructor = special method that runs automatically when you use new, its job is to set up the object
        // rules : same name as the class, no return type (not even void)
        // you can have many constructors as long as the parameters are different (overloading)
        // : this(...)  calls another constructor in the same class
        // : base(...)  calls the constructor of the parent class, we will see it in the inheritance folders
    }
}
