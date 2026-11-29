using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace upcastDowncast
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

            public void Eat()
            {
                Console.WriteLine($"{name} is eating");
            }
        }

        class Dog : Animal
        {
            public Dog(string name) : base(name) { }

            public void Bark()
            {
                Console.WriteLine($"{name} says woof!");
            }
        }

        class Cat : Animal
        {
            public Cat(string name) : base(name) { }

            public void Meow()
            {
                Console.WriteLine($"{name} says meow!");
            }
        }



        static void Main(string[] args)
        {

            // UPCASTING : child -> parent. automatic, no special syntax, always safe (every Dog IS an Animal)
            Dog dog = new Dog("Rex");
            Animal animal = dog;                    // still the same one object in memory, we just look at it through an Animal "window"

            animal.Eat();                           // fine, Animal has Eat()
            // animal.Bark();                       // error, the variable type is Animal, and Animal doesnt know Bark() even though the real object is a Dog


            // DOWNCASTING : parent -> child. you must write it yourself with (Type), because the compiler cant be sure
            Dog backToDog = (Dog)animal;            // works, because the real object really is a Dog
            backToDog.Bark();


            // wrong downcast = crash at runtime, the real object is a Dog, not a Cat
            try
            {
                Cat cat = (Cat)animal;              // crashes right here, so the next line never runs
                cat.Meow();
            }
            catch (InvalidCastException ex)
            {
                Console.WriteLine("crash : " + ex.Message);
            }


            // safer way 1 : "as" tries to cast, and gives null instead of crashing if it fails
            Cat maybeCat = animal as Cat;
            if (maybeCat == null)
            {
                Console.WriteLine("animal is not a Cat");
            }

            Dog maybeDog = animal as Dog;
            if (maybeDog != null)
            {
                maybeDog.Bark();
            }


            // safer way 2 : "is" checks the type and gives true / false
            if (animal is Dog)
            {
                Console.WriteLine("animal is a Dog");
            }

            // "is" can also cast in the same line, if its true then d is ready to use, shortest and cleanest
            if (animal is Dog d)
            {
                d.Bark();
            }


            // real use : a list with mixed animals, and each one has its own special action
            List<Animal> animals = new List<Animal> { new Dog("Buddy"), new Cat("Tom"), new Dog("Max") };

            foreach (Animal a in animals)
            {
                if (a is Dog dogInList)
                {
                    dogInList.Bark();               // only dogs get here
                }
                else if (a is Cat catInList)
                {
                    catInList.Meow();               // only cats get here
                }
            }
        }


        // upcast   : Animal animal = dog;           automatic, always works
        // downcast : Dog dog = (Dog)animal;         manual, crashes if the real object is not that type
        // as       : Dog dog = animal as Dog;       no crash, gives null if not that type
        // is       : if (animal is Dog d)           check and cast together

        // tip : if you find yourself using "is" a lot to check the type, think again, maybe a virtual method + override (polymorphism) does it better
    }
}
