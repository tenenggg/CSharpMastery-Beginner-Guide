    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace classes
{
    internal class Program
    {

        /*
        struct Person
        {

            public string name;
            public int age;

            public Person (string name, int age)                                                 example 1 of struct, normal
            {
                this.name = name;
                this.age = age;
            }

        }




                struct Person
        {
            public string name;
            public int age;

            public Person(string name)
            {
                this.name = name;
                this.age = -1;        // must assign age too                             example 2 of struct, multiple constructor but 
            }
                                                                                         not single empty fields   
                                                                                         struct can't make empty constructor like class
            public Person(int age)                                                       and flexible like class
            {
                this.name = "";       // must assign name too
                this.age = age;
            }

            public Person(string name, int age)
            {
                this.name = name;
                this.age = age;
            }
        }
        */

        class Person
        {

            public string name;
            public int age;


            public Person()                          // for class, you can make bunch of constructors and options, so that at main
            {                                        // you can either use the default constructor, or name, or age, or both
            }
            public Person(string name)               // you can also assign the default value of other variable like name = "" or age = -1
            {                                        // even if the constructor should have 1 argument
                this.name = name;                    // but if not assigned, string = null and int = 0
            }                                        // which are its default value   
            public Person(int age)
            { 
                this.age = age;
            }
            public Person(string name, int age)
            {
                this.name = name;
                this.age = age;
            }

        }




        static void Main(string[] args)
        {
            Person person = new Person("aba", 23);      // to insert value to class  you can chose to put name,or age or both or not,
                                                        // but if we dont create the constructor for each one of the data, we can't insert only 1 data at a time
                                                        // if it is struct, you can still have multiple constructors, but
                                                        // every constructor must assign all the fields, look above for examples

            // person = new Person();                   // assigning again creates a new object, and person now points to it.

                                        // the old object has no reference left, so the garbage collector frees it from memory later                                                

            Console.WriteLine(person.name);
            Console.WriteLine(person.age);


            Console.Write("enter your new name : ");
            string newName = Console.ReadLine(); 
            
            Console.Write("enter your new age : ");
            int newAge = Convert.ToInt32(Console.ReadLine());

            person = new Person(newName, newAge);


            Console.WriteLine(person.name);
            Console.WriteLine(person.age);



        }


        // struct = value type (the object's value itself is copied on assignment), good for small simple data like a point or coordinate
        // class = reference type (the object's reference is copied on assignment), supports inheritance, good for bigger or more complex objects




        // Person person = new Person();

        // Person    (left)     -> which buttons you can press, what classes members u can used, what the thing really is
        // person()  (right)    -> who answers, what classes members will be the result

        /*

        1. Animal animal = new Dog(); ✅
           You can use Animal's members, and they run Dog's version. One catch: that's only for virtual/override methods. 
           A non-virtual method like Move() still gives "Animal moves" which is the animal's method.

        2. Dog animal = new Dog(); ✅
           You can use Dog's members, and they run Dog's version.

        3. Animal animal = new Animal(); ✅
           You can use Animal's members, and they run Animal's version.

        4. Dog animal = new Animal(); ❌ Compile error.
           This one never runs. The remote has Dog buttons, but the real thing is just a plain Animal.
           If you pressed a Dog-only button like Bark(), nothing could answer, so C# blocks it from the start.

        */




    }
}