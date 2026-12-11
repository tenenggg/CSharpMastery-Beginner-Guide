using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace virtualOverride
{
    internal class Program
    {

        class Animal
        {
            public string name;

            public Animal(string name)
            {
                this.name = name;
            }

            // virtual = "children are ALLOWED to replace this method with their own version"
            // without the word virtual, the child cant change it
            public virtual void MakeSound()
            {
                Console.WriteLine($"{name} makes a sound");               // the default behaviour
            }
        }



        class Dog : Animal
        {
            public Dog(string name) : base(name) { }

            // override = "yes i am replacing the parent's method"
            // the name, return type and parameters must be exactly the same as the virtual one
            public override void MakeSound()
            {
                Console.WriteLine($"{name} says woof!");
            }
        }

        class Cat : Animal
        {
            public Cat(string name) : base(name) { }

            public override void MakeSound()
            {
                Console.WriteLine($"{name} says meow!");
            }
        }

        // Fish doesnt override anything, so it just uses the default version from Animal
        class Fish : Animal
        {
            public Fish(string name) : base(name) { }
        }

        // Puppy inherits from Dog (a chain), and overrides again. base.MakeSound() runs Dog's version first, then adds more
        class Puppy : Dog
        {
            public Puppy(string name) : base(name) { }

            public override void MakeSound()
            {
                base.MakeSound();
                Console.WriteLine($"{name} also squeaks!");
            }
        }



        static void Main(string[] args)
        {

            Animal animal = new Animal("Something");
            Dog dog = new Dog("Rex");
            Cat cat = new Cat("Tom");
            Fish fish = new Fish("Nemo");
            Puppy puppy = new Puppy("Bobo");

            animal.MakeSound();             // Animal's version
            dog.MakeSound();                // Dog's version
            cat.MakeSound();                // Cat's version
            fish.MakeSound();               // no override, so Animal's version
            puppy.MakeSound();              // Dog's version (through base) + the extra line
        }


        // remember when we did : public override string ToString() in the Person class?
        // it worked because in the class called object, ToString() is already marked virtual. thats the whole secret
 

        // virtual   (in the parent) : you MAY override it, if you dont, the parent's version is used
        // override  (in the child)  : replaces the parent's version
        // a method that is not virtual cant be overridden, the compiler will give an error

        // override vs overload, dont mix them up :
        // overload  = same name, DIFFERENT parameters, in the same class
        // override  = same name, SAME parameters, in the child class replacing the parent's virtual one
    }
}
