using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace staticMembers
{
    internal class Program
    {

        class Student
        {
            public static int totalStudents = 0;        // static : belongs to the CLASS, only ONE shared copy for every student
            public string name;                         // normal (instance) : every object has its own copy


            public Student(string name)
            {
                this.name = name;
                totalStudents++;                        // every time an object is created, the same shared counter goes up
            }


            public void Introduce()                     // instance method : needs an object to call it
            {
                Console.WriteLine($"hi, i am {name}");
            }

            public static void PrintTotal()             // static method : called using the class name, no object needed
            {
                Console.WriteLine($"total students : {totalStudents}");

                // Console.WriteLine(name);             // error, static method has no object, so it doesnt know which student's name
            }
        }



        // static class : cant create objects from it at all, it only holds static members
        // good for helper / utility functions, Console and Math are static classes too
        static class MathHelper
        {
            public const double Pi = 3.14159;           // const is secretly static too, belongs to the class

            public static int Square(int number)
            {
                return number * number;
            }
        }



        static void Main(string[] args)
        {

            Console.WriteLine(Student.totalStudents);               // 0, use ClassName.member for static, not the object name

            Student s1 = new Student("Aba");
            Student s2 = new Student("Imam");
            Student s3 = new Student("Bom");

            s1.Introduce();                                         // instance : use the object
            s2.Introduce();
            s3.Introduce();
            Student.PrintTotal();                                   // static   : use the class name -> 3

            // s1.totalStudents                                     // error, you cant reach static through an object

            Console.WriteLine(MathHelper.Square(5));                // 25
            Console.WriteLine(MathHelper.Pi);

            // MathHelper helper = new MathHelper();                // error, cant create object of a static class
        }


        // this is also why every function in your function folders had to be static
        // Main is static, and a static method can only call other static things directly, without making an object first

        // instance = belongs to each object      (name, age, Introduce())
        // static   = belongs to the class itself (totalStudents, PrintTotal(), Math.Sqrt(), Console.WriteLine())

        // use static for things that are shared or dont depend on any one object, like a counter, a constant or a helper function

        // there is also a static constructor (static Student() { }), it runs once automatically before the class is first used
        // used for setting up static fields that need more than a simple value, no access modifier and no parameters allowed
    }
}
