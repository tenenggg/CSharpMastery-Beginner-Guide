using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baseKeyword
{
    internal class Program
    {

        class Animal
        {

            // this is called auto implementated properties
            public string Name { get; set; }                // property format, but without validation, and are wrote at fields
            public int Age { get; set; }                    // cause the way we write property before is by create another line and also with validation

            public Animal(string name, int age)
            {
                Name = name;                                         // it ge   ts the fields now through property, so not this.name anymore
                Age = age;
                Console.WriteLine("Animal constructor ran");
            }

            public override string ToString()
            {
                return ($"{Name}, {Age} years old");
            }
        }



        class Dog : Animal
        {
            public string Breed { get; set; }

            // constructors are not inherited, so Dog must write its own, only fields and methods are inherited
            // : base(name, age) means "call the PARENT's constructor first and give it these values(dog's parameter)",
            // and that values will go through get & set of parent's constructor
            
            // so the parent sets up name and age, and Dog only needs to set up the Breed that is new, thats why above only have breed constructors
            public Dog(string name, int age, string breed) : base(name, age)
            {
                Breed = breed;
                Console.WriteLine("Dog constructor ran");
            }

            // base.something also lets you call the parent's version of a method from inside the child
            // here we reuse Animal's ToString() and just add the breed behind it, instead of writing the whole thing again
            // so we have the parents tostring + our tostring
            public override string ToString()
            {
                return (base.ToString() + $", breed : {Breed}");
            }
        }



        // what if the child doesnt write : base(...) at all?
        // C# secretly adds : base() for you, which calls the parent's EMPTY constructor
        // but Animal doesnt have an empty constructor (we wrote one with parameters, so the free one is gone)
        // so a child like below would be an error, because the compiler cant find Animal() to call

        // class Cat : Animal
        // {
        //     public Cat(string name)           // error : Animal has no constructor that takes 0 arguments
        //     {
        //     }
        // }

        // fix : either add : base(name, 0) here, or give Animal an empty constructor too



        static void Main(string[] args)
        {

            Dog dog = new Dog("Rex", 3, "Husky");           // look at the output order : Animal constructor first, THEN Dog constructor
                                                            // parent must be built first, because the child sits on top of it
            Console.WriteLine(dog);
        }


        // : this(...)  -> call another constructor in the SAME class
        // : base(...)  -> call a constructor in the PARENT class
        // base.Method() -> call the parent's version of a method (only the parent's public or protected ones)
    }
}
