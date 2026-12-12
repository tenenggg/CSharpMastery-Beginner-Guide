using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sealedAndMethodHiding
{
    internal class Program
    {

        class Animal
        {
            public virtual string Speak()
            {
                return "...";
            }

            public string Move()                                // NOT virtual
            {
                return "Animal moves";
            }
        }



        class Dog : Animal
        {
            // sealed override : this Dog overrides it, but nobody below Dog is allowed to override it again, but below animal still can
            public sealed override string Speak()
            {
                return "woof";
            }

            // method hiding : Move() in Animal is not virtual so we cant override it, but we can still write a new method with the same name
            // "new" tells the compiler "yes i know the parent has the same name, i am hiding it on purpose"
            // without new it still works, but you get a warning
            public new string Move()
            {
                return "Dog runs";
            }
        }

        class Puppy : Dog
        {
            // public override string Speak()           // error, Dog sealed it, so Puppy can't override Speak() anymore
            // {
            //     return "yip";
            // }
        }



        // sealed class : nobody can inherit from it at all
        sealed class Cat : Animal
        {
            public override string Speak()
            {
                return "meow";
            }
        }

        // class PersianCat : Cat { }                       // error, cannot inherit from a sealed class



        static void Main(string[] args)
        {

            Dog dog = new Dog();                            // Dog has no constructor written, so the compiler adds a hidden
                                                            // parameterless one: public Dog() : base() { }  (calls Animal's too)
                                                            // (even if Dog had fields, they'd just get default values: 0, null, false)
            Animal animal = new Dog();                      // same kind of object (a full Dog), one held in a Dog variable, one in an Animal variable

            // Left side (Animal animal): the variable type. "Make a variable named animal that can refer to any Animal (or child of Animal)."
            //                            since Animal is a class, the variable holds a REFERENCE to the object, not the object itself
            // Right side (new Dog())   : creates a Dog object on the heap using Dog's constructor

            // the variable type decides what you can CALL (compile time)
            // the object type decides which OVERRIDE runs (runtime)

            // Dog dog = new Dog();      : can call Animal + Dog members
            // Animal a = new Dog();     : can only call Animal members, BUT:
            //                             - virtual/override methods still run Dog's version  (a.Speak() -> woof)
            //                             - hidden (new) methods run Animal's version         (a.Move()  -> Animal moves)
            //                             - the Dog stuff is still there, just not visible; cast back to reach it:
            //                               ((Dog)a).Move()  -> Dog runs
            
            // members = everything belongs to a class


            // override : the REAL object decides
            Console.WriteLine(dog.Speak());                 // woof
            Console.WriteLine(animal.Speak());              // woof, still Dog's version

            // hiding : the VARIABLE type decides
            Console.WriteLine(dog.Move());                  // Dog runs
            Console.WriteLine(animal.Move());               // Animal moves   <- this is the trap, the Dog's version is ignored

            Puppy puppy = new Puppy();
            Console.WriteLine(puppy.Speak());               // woof, inherited from Dog
        }


        // override (virtual) -> polymorphism works, the child's version runs even through a parent variable
        // new (hiding)       -> polymorphism is broken, which one runs depends on the variable type, so it can be confusing
        // so most of the time use virtual + override, and only use new when you cant change the parent (like a class from a library)

        // sealed is used to stop further changes, either to a method (sealed override) or a whole class (sealed class)
        // fun fact : string is a sealed class, thats why you cant write class MyString : string
    }
}
