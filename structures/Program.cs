using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace structures
{
    internal class Program
    {
       
        struct Person
        {
            public string name;
            public int age;
            public int birthMonth;  
            public int number;

            
            public Person(string name, int age, int birthMonth, int number)
            {
                this.name = name;
                this.age = age;
                this.birthMonth = birthMonth;
                this.number = number;
            }
        }

        static void Main(string[] args)
        {
            Person person;
            person = ReturnPerson();             // assigning the function that return an instance of person with values(user inputted), into the variable

            Console.WriteLine($"{person.name} - {person.age} - {person.birthMonth} - {person.number}");
        }



        // here we ask input from user and make the data into a struct formated
        static Person ReturnPerson()
        {
            Console.Write("Enter your name: ");
            string name = Console.ReadLine() ?? string.Empty;

            Console.Write("Enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter your birth month: ");
            int birthMonth = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter your favourite number: ");
            int number = Convert.ToInt32(Console.ReadLine());

            return new Person(name, age, birthMonth, number);                 // creating instance of Person with newly inputted values(by user) and return it
        }
    }
}
            // Returning a struct is often cleaner than using multiple 'out' parameters