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


            // 1. default constructor : no parameters
            // if you dont write ANY constructor, C# gives the class a hidden empty one for free.
            // but the moment you write any constructor yourself, that free one disappears.
            // so if you still want new Person() to work, you have to write it yourself like this
            public Person()
            {
                name = "Unknown";
                age = -1;
                Console.WriteLine("constructor 1 (empty) ran");
            }


            // 2. constructor with 1 parameter
            // : this(...) means "call another constructor in this same class first", its called constructor chaining
            // this way we dont repeat the same assignment code in every constructor
            // the chained one (constructor 3) runs FIRST, then the body of this one runs after
            public Person(string name) : this(name, -1)
            {
                Console.WriteLine("constructor 2 (name only) ran");
            }


            // 3. constructor with all the parameters, the main one that really assigns the fields
            public Person(string name, int age)
            {
                this.name = name;
                this.age = age;
                Console.WriteLine("constructor 3 (name and age) ran");
            }


            // this is the constructor overloading : same name (the class name), different parameters
            // C# picks the right one by looking at what you put inside new Person(...)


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


            // object initializer : runs the empty constructor first, then assigns the public fields one by one
            // only works if the fields are public (or properties with public set)
            Person p4 = new Person() { name = "Bom", age = 23 };
            Console.WriteLine(p4);

        }


        // constructor = special method that runs automatically when you use new, its job is to set up the object
        // rules : same name as the class, no return type (not even void)
        // you can have many constructors as long as the parameters are different (overloading)
        // : this(...)  calls another constructor in the same class
        // : base(...)  calls the constructor of the parent class, we will see it in the inheritance folders
    }
}
