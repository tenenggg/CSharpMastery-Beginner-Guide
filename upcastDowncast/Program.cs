using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace upcastDowncast
{
    internal class Program
    {
        // Casting does NOT create a new object, and does NOT modify the object
        // "new" is the only thing that creates an object. casting just gives another variable (reference) pointing to the SAME object
        //
        //   Dog dog = new Dog("Rex");      -> creates 1 object
        //   Animal animal = dog;           -> same object, viewed as Animal
        //   Dog backToDog = (Dog)animal;   -> same object, viewed as Dog again, confuse? more detailed explaination below
        //
        //   1 object, 3 variables. change dog.Name and animal.Name + backToDog.Name change too
        //   variable type only decides WHAT YOU CAN CALL : through animal only Eat(), through dog/backToDog Eat() + Bark()
        //   the object itself is always a Dog, it never turns into an Animal and back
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
            Animal animal = dog;                    // it becomes Animal animal = new Dog("Rex"), which we can call Animal's members, but not new object, new variable only
                                                    // and if a method was overriden, Dog's version is the one that runs.

            animal.Eat();                           // fine, Animal has Eat()
            // animal.Bark();                       // error, the variable type is Animal, and Animal doesnt know Bark() even though the real object is a Dog
            Console.WriteLine();



            // DOWNCASTING : parent -> child. you must write it yourself with (Type), because the compiler cant be sure
            Dog backToDog = (Dog)animal;            // works, because the real object really is a Dog, if u type wrongly, the compiler will warn u
            backToDog.Bark();
            Console.WriteLine();

            // wrong downcast = crash at runtime, the real object is a Dog, not a Cat
            try
            {
                Cat cat = (Cat)animal;              // crashes right here, so the next line never runs
                cat.Meow();
            }
            catch (InvalidCastException ex)
            {
                Console.WriteLine("crash : " + ex.Message);
                Console.WriteLine();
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
                Console.WriteLine();
            }


            // safer way 2 : "is" checks the type and gives true / false
            if (animal is Dog)
            {
                Console.WriteLine("animal is a Dog");
            }

            // "is" can also cast in the same line, if its true then d is ready to use, shortest and cleanest
            // check is Dog an animal type? and then make Dog d, which d is holding Dog reference
            if (animal is Dog d)
            {
                d.Bark();
                Console.WriteLine();
            }


            // real use : a list with mixed animals, and each one has its own special action
            List<Animal> animals = new List<Animal> {
                new Dog("Buddy"),
                new Cat("Tom"),
                new Dog("Max")
            };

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

        /*


             UPCAST   : "child -> parent" = VARIABLE TYPE goes from Dog to Animal, the object stays a Dog
                        "up" because the parent is drawn on top : Animal (top) <- Dog (bottom)
                        always safe, no syntax needed : Animal animal = dog;
            
             DOWNCAST : "parent -> child" = VARIABLE TYPE goes from Animal back to Dog, the object stays a Dog
                        "down" because you move down the hierarchy : Animal (top) -> Dog (bottom)
                        can fail, so it needs (Dog), as, or is : the compiler can't be sure the Animal variable really holds a Dog



            DOWNCAST (Animal -> Dog), all 3 ways make sense here

            Dog d1 = (Dog)animal;
            Dog d2 = animal as Dog;
            if (animal is Dog d3) { }

            UPCAST (Dog -> Animal), you can use them, but there's no point

            Animal a1 = (Animal)dog;         // works, but useless, just write: Animal a1 = dog;
            Animal a2 = dog as Animal;       // never null, so no point
            if (dog is Animal a3) { }        // always true, the compiler even warns you


            (Dog)animal      →  [after] (before)
            animal as Dog    →  (before) as [after]
            animal is Dog d  →  (before) is [after] newVar


        */

    }
}
