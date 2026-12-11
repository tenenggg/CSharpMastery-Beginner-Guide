using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace polymorphism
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

            public virtual void MakeSound()
            {
                Console.WriteLine($"{name} makes a sound");
            }
        }

        class Dog : Animal
        {
            public Dog(string name) : base(name) { }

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

        class Cow : Animal
        {
            public Cow(string name) : base(name) { }

            public override void MakeSound()
            {
                Console.WriteLine($"{name} says moooo!");
            }
        }



        // polymorphism = "many forms"
        // this function only knows about Animal, but you can pass in a Dog, a Cat, a Cow, anything that is an Animal
        static void WakeUp(Animal animal)
        {
            Console.WriteLine("good morning!");
            animal.MakeSound();                         // which MakeSound() runs? depends on the REAL object, not on the word Animal
        }



        static void Main(string[] args)
        {

            // a List<Animal> can hold any child of Animal, because a Dog IS an Animal
            // this is the collection initializer, same as writing animals.Add(...) one by one
            List<Animal> animals = new List<Animal>
            {
                new Dog("Rex"),
                new Cat("Tom"),
                new Cow("Bessie"),
                new Animal("Mystery")
            };


            // 2 ways of running the function to display each data in list
            foreach (Animal animal in animals)
            {
                animal.MakeSound();
            }

            Console.WriteLine();

            for (int i = 0; i < animals.Count; i++)
            {
                animals[i].MakeSound();
                    
            }

            Console.WriteLine();


            WakeUp(new Dog("Buddy"));                   // Dog gets passed into a parameter of type Animal, totally fine
            Console.WriteLine();
            WakeUp(new Cow("Daisy"));
            Console.WriteLine();

            // normal array works the same way
            Animal[] farm = { new Cow("Moo"), new Cat("Kitty") };
            farm[0].MakeSound();
            farm[1].MakeSound();
        }


        // why is this useful?
        // the loop and WakeUp() were written once. if tomorrow you add class Duck : Animal with its own MakeSound()
        // you DONT need to change the loop or WakeUp() at all, the new Duck just works

        // 2 things needed for it to work :
        // 1. the parent method must be virtual (or abstract, see abstractClass folder)
        // 2. the child must override it (not hide it with new, see sealedAndMethodHiding folder)

        // variable type (left side, Animal)  = what you are ALLOWED to call
        // real object type (right side, Dog) = which version actually RUNS
    }
}
