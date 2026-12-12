using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace abstractClass
{
    internal class Program
    {

        // abstract class : a class that is too general to exist alone, it only exists to be inherited
        // what does a plain "Shape" look like? you cant draw it or calculate its area, only Circle, Rectangle etc can
        abstract class Shape
        {
            public string name;

            public Shape(string name)                   // abstract class can still have fields and constructors, the children call it with base key(inheritance)
            {
                this.name = name;
            }

            // abstract method : NO body, only the signature and a semicolon
            // it forces every child to write its own version, because the parent has no idea how
            // you dont write virtual here, abstract is already virtual by nature
            public abstract double Area();
            public abstract double Perimeter();

            // normal method with a body is also allowed, and its shared by every child
            public void Describe()
            {
                Console.WriteLine($"{name} : area = {Area():F2}, perimeter = {Perimeter():F2}");       // F2 = 2 decimal places
            }
        }



        class Circle : Shape
        {
            public double radius;


            // no "name" parameter here because Circle passes it to base immediately (hardcoded "Circle")
            // if we DID add a name parameter, main would have to give it : new Circle("Circle", 5)
            // but since we didnt, main only gives the radius : new Circle(5)
            // either way the parent constructor still gets a name, the difference is WHO decides it (main or the child class)
            // same as at rectangle
            public Circle(double radius) : base("Circle")
            {
                this.radius = radius;
            }

            // must override ALL the abstract methods, otherwise it is an error
            public override double Area()
            {
                return Math.PI * radius * radius;
            }

            public override double Perimeter()
            {
                return 2 * Math.PI * radius;
            }
        }

        class Rectangle : Shape
        {
            public double width;
            public double height;

            public Rectangle(double width, double height) : base("Rectangle")
            {
                this.width = width;
                this.height = height;
            }

            public override double Area()
            {
                return width * height;
            }

            public override double Perimeter()
            {
                return 2 * (width + height);
            }
        }



        static void Main(string[] args)
        {

            // Shape shape = new Shape("test");         // error, cannot create an object of an abstract class, since abtract is only 

            Circle circle = new Circle(5);              // dont need to insert name, because at class already inserted, only radius
            Rectangle rectangle = new Rectangle(4, 6);

            circle.Describe();
            rectangle.Describe();
            Console.WriteLine();

            // but you CAN use the abstract class as a variable type, thats polymorphism again
            List<Shape> shapes = new List<Shape> { 
                new Circle(1), 
                new Rectangle(2, 3), 
                new Circle(2.5) 
            };

            double totalArea = 0;
            foreach (Shape shape in shapes)
            {
                shape.Describe();
                totalArea += shape.Area();
            }

            Console.WriteLine($"total area : {totalArea:F2}");
        }


        // ============================================================
        // WHY ABSTRACT METHOD, AND NOT A NORMAL OR VIRTUAL METHOD?
        // ============================================================
        //
        // 1. why not a normal method?
        // a normal method in the parent gets inherited and the child can use it, but for Area() the parent cant do the real math,
        // because calculating area needs the child's fields (radius, width, height), and the parent cant see them
        // the parent only knows its own fields (name), and putting radius in Shape makes no sense because a rectangle has no radius
        //
        // 2. why not a virtual method then? (like MakeSound in Animal, go see file virtualOverride)
        // MakeSound() only uses the parent's field (name), so the parent CAN write a real body -> virtual, child MAY override
        // Area() needs the child's fields, so the parent CANT write a real body -> abstract, child MUST override
        // if we forced Area() to be virtual, the body would need a made-up value (return 0), and if a child forgets to override it,
        // it silently gives area = 0, no error, and the results are wrong
        //
        // 3. so abstract it is
        // the parent just declares "every shape has Area()" with no body, and each child overrides it with the real math using its own fields
        // the compiler FORCES every child to override it, so we cant forget
        // Describe() in the parent can still call Area(), and at runtime it runs the child's version
        //
        // SUMMARY :
        // normal   = same logic for every child, parent writes it once (e.g. Describe)
        // virtual  = parent has a sensible default (uses parent's fields), child MAY override (e.g. MakeSound)
        // abstract = parent cant write it (needs child's fields), child MUST override (e.g. Area, Perimeter)
    }
}
