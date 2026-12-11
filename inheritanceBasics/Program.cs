using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inheritanceBasics
{
    internal class Program
    {

        // parent class (also called base class / super class)
        // put everything that ALL animals share here, so we dont copy paste it in every animal class
        class Animal
        {
            public string name;
            public int age;

            public void Eat()
            {
                Console.WriteLine($"{name} is eating");
            }

            public void Sleep()
            {
                Console.WriteLine($"{name} is sleeping");
            }
        }



        // child class (also called derived class / sub class)
        // ": Animal" means Dog inherits from Animal, so Dog automatically gets name, age, Eat() and Sleep()
        // and then Dog adds its own stuff on top, which only dogs have
        class Dog : Animal
        {
            public void Bark()
            {
                Console.WriteLine($"{name} says woof!");
            }
        }

        class Cat : Animal
        {
            public void Meow()
            {
                Console.WriteLine($"{name} says meow!");
            }
        }



        static void Main(string[] args)
        {

            Dog dog = new Dog();                // creating instance, its initial value is the default value
            dog.name = "Rex";                   // name and age are not written inside Dog, but they are inherited from Animal
            dog.age = 3;

            dog.Eat();                          // inherited from Animal
            dog.Sleep();                        // inherited from Animal
            dog.Bark();                         // Dog's own
            Console.WriteLine($" the dog's age is {dog.age}");


            Cat cat = new Cat();                // creating instance, its initial value is the default value
            cat.name = "Tom";

            cat.Eat();                          // same Eat() code, written only once in Animal
            cat.Meow();
            Console.WriteLine($" the dog's age is {cat.age}");         // since we dont set the cat's age, it will be default value





            // remember when we override ToString() in the Person class? Where did that ToString() come from?
            // every class secretly inherits from the biggest parent called object, so class Animal is really class Animal : object
            // thats why even a plain class like Dog already has ToString() and Equals() without us writing it
            Console.WriteLine(dog);              // object's default ToString(), only prints the class name
        }


        // inheritance = "is a" relationship. a Dog IS an Animal, a Cat IS an Animal. if the sentence sounds wrong, dont use inheritance
        // (a Car is not a Engine, a car HAS an engine, thats something else called composition)

        // why use it : reuse code, no copy paste, and fix or change something once in the parent and every child gets it

        // C# rules :
        // a class can only have ONE parent class (no multiple inheritance), but the parent can have its own parent (a chain)
        // the child gets the parent's public and protected members. private ones exist but the child code cant touch them
        // constructors are NOT inherited, thats what the base keyword is for, see the baseKeyword folder
    }
}
