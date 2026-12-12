using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace accessModifiers
{
    internal class Program
    {
        // access modifiers are keyword , which is : public, private, protected, internal
        // it controls the field's accessibilities


        // BankAccount is a perfect real life example of ENCAPSULATION :
        // balance is private, so nobody outside can do account.balance = 1000000
        // the only way to change it is Deposit() and Withdraw(), and both check the amount first
        // so the class protects its own data, and access modifiers are the tool that makes encapsulation possible
        // (private = hide it, public = the controlled door to it)

        // BankAccount is a perfect real life example of ENCAPSULATION :
        // balance is private, so nobody outside can do account.balance = 1000000
        // the only way to change it is Deposit() and Withdraw(), and both check the amount first
        // so the class protects its own data, and access modifiers are the tool that makes encapsulation possible
        // (private = hide it, public = the controlled door to it)

        class BankAccount
        {
            public string owner;                        // public    : anyone can use it, from anywhere
            private double balance;                     // private   : only code INSIDE this class can use it
            protected string accountNumber;             // protected : only code INSIDE this class and its child classes only (the child part is explained below)
            internal string branch = "KL";              // internal  : anywhere inside this same project, but not other projects


            public BankAccount(string owner, string accountNumber)
            {
                this.owner = owner;
                this.accountNumber = accountNumber;
            }

            public void Deposit(double amount)          // balance is private, so outsiders must go through public methods like this
            {
                if (amount > 0)
                {
                    balance += amount;
                }
            }

            public double GetBalance()
            {
                return balance;
            }

            private void Audit()                        // private method, only used by other methods inside this class
            {
                Console.WriteLine("audit : checking balance...");
            }

            public void Withdraw(double amount)
            {
                Audit();                                // allowed, we are inside the class

                if (amount > 0 && amount <= balance)
                {
                    balance -= amount;
                }
            }
        }



        // the ": BankAccount" means SavingsAccount is a child of BankAccount, we will learn inheritance properly in the next folders
        // for now just know : base(...) calls the parent constructor, and the child gets the parent's public and protected members
        class SavingsAccount : BankAccount
        {
            public SavingsAccount(string owner, string accountNumber) : base(owner, accountNumber)
            {
            }

            public void ShowAccountNumber()
            {
                Console.WriteLine(accountNumber);       // works, protected is visible inside child classes

                // Console.WriteLine(balance);          // error, private is NOT visible to the child, even though the child is a BankAccount
            }
        }



        static void Main(string[] args)
        {

            SavingsAccount account = new SavingsAccount("Aba", "1234-5678");

            Console.WriteLine(account.owner);           // public, ok
            Console.WriteLine(account.branch);          // internal, ok because Main is in the same project

            account.Deposit(500);
            Console.WriteLine(account.GetBalance());    // only reach balance through the public method

            account.Withdraw(100);
            Console.WriteLine(account.GetBalance());

            account.ShowAccountNumber();                // Main cant touch accountNumber, but the child's public method can show it

            // account.balance = 1000000;               // error, private
            // account.accountNumber                    // error, protected is not visible outside the class family, Main is not a child
            // account.Audit();                         // error, private method
        }


        // from most open to most closed :
        // public      -> everywhere
        // internal    -> same project only
        // protected   -> own class + child classes
        // private     -> own class only

        // there are also combinations : protected internal (child OR same project), private protected (child AND same project)

        // if you write nothing, the default is the most closed one :
        //   class members (fields, methods)      -> private
        //   top level class                      -> internal

        // good habit : start with private, only open up what really needs to be opened
    }


    // Encapsulation: Hide internal data with access modifiers (`private`) and expose controlled access via properties (`get`/`set`) and methods.
    // keywords     : private, protected, internal

    // Inheritance:   Child (`: Parent`) inherits accessible members (fields, properties, methods), NOT constructors; uses `: base(...)` to run Parent's constructor first.
    // keywords   :   : base(x, y) 

    // Polymorphism:  "Many forms" -> same call, different behavior:
    //                1) Runtime (`virtual`/`override`): runs the actual object's method at runtime.
    //                2) Compile-time (Overloading): same method name, different parameters; compiler picks the match before runtime.
    // keywords    :   virtual, override

    // Abstract    :  A class too general to exist alone (`abstract class Shape`), it only exists to be inherited; cannot `new` it(creating an instances of it).
    //                Can have abstract methods (no body, child MUST `override`), normal methods, fields, properties, constructors.
    //                Use abstract method when the parent can't write the body (needs child's fields), virtual when it has a sensible default.
    //                Can still be used as a variable type -> `List<Shape>` holds Circle, Rectangle (polymorphism).
    // keywords    :  abstract, override
}
