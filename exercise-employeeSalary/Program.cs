using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exercise_employeeSalary
{
    internal class Program
    {

        // exercise : employee payroll
        // 1. make an abstract class Employee with a name, a base salary, a constructor and an abstract CalculateSalary()
        // 2. make 3 children, each calculates the salary differently :
        //      Manager   = base salary + bonus
        //      Developer = base salary + (overtime hours x overtime rate)
        //      Intern    = base salary + fixed allowance
        // 3. override ToString() in Employee so that it prints the name and the final salary
        // 4. put everyone inside one List<Employee>, then print everybody, the total payroll, and the highest paid employee
        // 5. extra : count how many managers are inside the list using "is"


        abstract class Employee
        {
            public string name;
            public double baseSalary;

            public Employee(string name, double baseSalary)
            {
                this.name = name;
                this.baseSalary = baseSalary;
            }

            public abstract double CalculateSalary();               // every type of employee has its own formula

            public override string ToString()
            {
                return ($"{name} : RM {CalculateSalary():N2}");     // N2 = thousand separator + 2 decimal places
            }
        }



        class Manager : Employee
        {
            public double bonus;

            public Manager(string name, double baseSalary, double bonus) : base(name, baseSalary)
            {
                this.bonus = bonus;
            }

            public override double CalculateSalary()
            {
                return baseSalary + bonus;
            }
        }

        class Developer : Employee
        {
            public int overtimeHours;
            public double overtimeRate;

            public Developer(string name, double baseSalary, int overtimeHours, double overtimeRate) : base(name, baseSalary)
            {
                this.overtimeHours = overtimeHours;
                this.overtimeRate = overtimeRate;
            }

            public override double CalculateSalary()
            {
                return baseSalary + (overtimeHours * overtimeRate);
            }
        }

        class Intern : Employee
        {
            public double allowance;

            public Intern(string name, double baseSalary, double allowance) : base(name, baseSalary)
            {
                this.allowance = allowance;
            }

            public override double CalculateSalary()
            {
                return baseSalary + allowance;
            }
        }



        static void Main(string[] args)
        {

            List<Employee> employees = new List<Employee>
            {
                new Manager("Aba", 8000, 2500),
                new Developer("Imam", 4500, 10, 40),
                new Developer("Bom", 4800, 5, 40),
                new Intern("Ali", 1200, 300)
            };


            double totalPayroll = 0;
            Employee highest = employees[0];                       // intialize the highest value at first index
            int managerCount = 0;

            foreach (Employee employee in employees)
            {
                Console.WriteLine(employee);                        // calls the overridden ToString(), which calls the right CalculateSalary()

                totalPayroll += employee.CalculateSalary();

                if (employee.CalculateSalary() > highest.CalculateSalary())        // if the current employee salary is higher than current highest, make it the highest
                {
                    highest = employee;
                }

                if (employee is Manager)
                {
                    managerCount++;
                }
            }

            Console.WriteLine();
            Console.WriteLine($"total payroll   : RM {totalPayroll:N2}");
            Console.WriteLine($"highest paid    : {highest.name}");
            Console.WriteLine($"managers        : {managerCount}");
        }


        // this exercise used almost everything from this chapter :
        // abstract class + abstract method, inheritance, base(...) constructor, override, polymorphism with List<Employee>, is
        // if tomorrow the company hires a new type like Designer, you only add a new class, the loop in Main doesnt change at all
    }
}
