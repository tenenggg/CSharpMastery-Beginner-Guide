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

            // Shape shape = new Shape("test");         // error, cannot create an object of an abstract class

            Circle circle = new Circle(5);
            Rectangle rectangle = new Rectangle(4, 6);

            circle.Describe();
            rectangle.Describe();


            // but you CAN use the abstract class as a variable type, thats polymorphism again
            List<Shape> shapes = new List<Shape> { new Circle(1), new Rectangle(2, 3), new Circle(2.5) };

            double totalArea = 0;
            foreach (Shape shape in shapes)
            {
                shape.Describe();
                totalArea += shape.Area();
            }

            Console.WriteLine($"total area : {totalArea:F2}");
        }


        // abstract vs virtual :
        // virtual   = has a default body, the child MAY override it
        // abstract  = no body at all, the child MUST override it

        // abstract class can have : abstract methods, normal methods, fields, properties, constructors
        // if a child doesnt override every abstract method, then that child must be marked abstract too

        // use it when : the parent is just an idea, and you want to force every child to follow the same "contract"
        // (next topic after this is usually interface, which is like an abstract class with only the contract and no code)
    }
}
