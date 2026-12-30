# C# Mastery Notes

These are my personal way of studying C#, by writing clean codes and detailed notes as comments. If you think this is also an effective way for you to learn C# and .NET fundamentals, feel free to clone and learn!

<p align="center">
  <a href="mindmap.png" target="_blank">
    <img src="mindmap.png" alt="C# Mastery Mind Map" width="100%" />
  </a>
  <br>
  <sub>🔍 <em>Tip: Click the mind map to view and zoom in full resolution. The mind map shows the main topics up to <code>ToString()</code> override. Control flow, number formatting, constructors, access modifiers and all of part 9 are only listed below.</em></sub>
</p>

## Overview
This repository is a step-by-step guide to C#, from beginner to intermediate. Every topic is a standalone, runnable console project. The code and the explanation (as comments) both live inside that folder's `Program.cs`.

The order below follows [`C# Syllabus Sequences.txt`](C%23%20Syllabus%20Sequences.txt), so you can go from top to bottom: fundamentals → strings → collections → functions → error handling → OOP.

---

## 🚀 Getting Started

### Prerequisites
All projects target **.NET Framework 4.8.1** and use the classic (non-SDK) `.csproj` format, so you need:
- **Windows** with [Visual Studio](https://visualstudio.microsoft.com/) (Community is free) and the **".NET desktop development"** workload installed.

> ⚠️ `dotnet run` does **not** work on these projects. The .NET CLI only runs SDK-style projects, and running it here gives the error *"Ensure you have a runnable project type"*. Use Visual Studio instead.

### Clone & Run
1. Clone the repository:
   ```bash
   git clone https://github.com/tenenggg/CSharpMastery-Beginner-Guide.git
   ```
2. Open `C#Mastery.slnx` in Visual Studio (2022 17.13+ supports `.slnx`).
3. In **Solution Explorer**, right-click the topic you want → **Set as Startup Project**.
4. Press **F5** (debug) or **Ctrl + F5** (run without debugging).

### How to Read Each Topic
- Open the folder's `Program.cs`. The notes are written as `//` and `/* */` comments next to the code they explain.
- Some files have extra examples in commented-out blocks marked *"uncomment to try"*. Uncomment them and run to see them work.
- Folders starting with `exercise-` are practice challenges that combine the topics before them.

---

## 📚 Syllabus & Learned Topics

### 1. Fundamentals & Console I/O
| Topic | Folder | What's inside |
|---|---|---|
| Data Types | [`DataTypes`](DataTypes/Program.cs) | `int`, `long`, `float`, `double`, `decimal` and their `L/F/D/M` suffixes, `string` vs `char`, `bool`, `MaxValue`/`MinValue`, `Convert.ToInt32()` etc., and keyword vs identifier vs literal |
| Console Input & Output | [`consoleInputOutput`](consoleInputOutput/Program.cs) | `Console.Write` vs `WriteLine`, `Console.ReadLine()` always returns a string, converting input to `int` |
| Operators, Remainder, `var` & `const` | [`Operator,remainder, var and co`](Operator%2Cremainder%2C%20var%20and%20co/Program.cs) | `++`/`--`, `+=`, pre vs post increment, string concatenation, `%` for odd/even, `var` vs `dynamic`, `const` |

### 2. Control Flow & Conditionals
| Topic | Folder | What's inside |
|---|---|---|
| If / Else | [`IfElse`](IfElse/Program.cs) | `if` / `else if` / `else` with `&&` and `\|\|` (switch has its own folder below) |
| Switch | [`Switch`](Switch/Program.cs) | `switch` / `case` / `break` / `default` |
| Loops | [`loop`](loop/Program.cs) | `for` loop, plus notes on `while`, `do-while` and `foreach` and when to use each |
| Exercise – Loop & If Else | [`loop&if else mini exercise`](loop%26if%20else%20mini%20exercise/Program.cs) | Multiplication quiz that loops until the answer is correct |

### 3. Parsing & Number Formatting
| Topic | Folder | What's inside |
|---|---|---|
| TryParse | [`TryParse Function`](TryParse%20Function/Program.cs) | `int.TryParse(input, out int result)`: safe conversion that returns `true`/`false` instead of crashing |
| Numeric Formatting | [`numeric formatting`](numeric%20formatting/Program.cs) | `string.Format("{0:0.00}")`, `ToString("C")` currency, `CultureInfo` for other countries |
| Exercise – Timetable | [`exercise-TimeTable`](exercise-TimeTable/Program.cs) | Multiplication table with `TryParse` and composite formatting |
| Exercise – FizzBuzz | [`exercise-fizzbuzz-game`](exercise-fizzbuzz-game/Program.cs) | Classic FizzBuzz using `%` |

### 4. Strings & Text Processing
| Topic | Folder | What's inside |
|---|---|---|
| Verbatim String Literal | [`VerbatimStringLiteral`](VerbatimStringLiteral/Program.cs) | Escape characters (`\n`, `\"`, `\\`) vs `@"..."` verbatim strings |
| String Formatting | [`stringFormatting`](stringFormatting/Program.cs) | Concatenation, composite formatting `{0}`, interpolation `$""`, `string.Concat()` |
| Empty Strings | [`emptyString`](emptyString/Program.cs) | Checking input with `string.Empty` |
| String Equals | [`stringEqualsFunction`](stringEqualsFunction/Program.cs) | `.Equals()` vs `==` for strings (both compare text), when `.Equals()` is useful, null safety |
| String Iteration | [`StringIteration(looping)`](StringIteration%28looping%29/Program.cs) | A string as a `char` array, looping with an index, `.Length`, `.Contains()`, `Thread.Sleep()` |
| String IsNullOrEmpty | [`StringisNullorEmptyFunc`](StringisNullorEmptyFunc/Program.cs) | `null` vs `""`, and `string.IsNullOrEmpty()` |
| Exercise – Print String Reverse | [`exercise-printStringReverse`](exercise-printStringReverse/Program.cs) | Printing a string backwards with a reverse `for` loop |
| Exercise – Password Checker | [`exercise-passwordChecker`](exercise-passwordChecker/Program.cs) | Confirm-password check with `IsNullOrEmpty` and `.Equals()` |
| Conditional Operator | [`conditional operator`](conditional%20operator/Program.cs) | Ternary `? :`, null-coalescing `??` / `??=`, and a rule of thumb for which to use |

📝 **Reference notes (no runnable code, just notes):**
| Topic | Folder | What's inside |
|---|---|---|
| String & Char Methods | [`String and Char Notes`](String%20and%20Char%20Notes/Program.cs) | Short cheat sheet: instance methods (`msg.Trim()`) vs static methods (`string.Join()`, `char.IsDigit()`) |
| Instance vs Static Methods (detailed) | [`Notes of Method on identifier or data type`](Notes%20of%20Method%20on%20identifier%20or%20data%20type/Program.cs) | Longer version of the above: why `msg.Contains()` works but `msg.IsNullOrEmpty()` doesn't |

### 5. Arrays & Collections
| Topic | Folder | What's inside |
|---|---|---|
| Arrays | [`arrays`](arrays/Program.cs) | Creating a fixed-size array from user input, `for` vs `foreach` |
| Array Sorting | [`arraysorting`](arraysorting/Program.cs) | Manual **bubble sort**, with `Array.Sort()` as the shortcut |
| Array Reverse | [`reversearray`](reversearray/Program.cs) | `Array.Reverse()`, plus a manual reverse in a commented block |
| Array Clearing | [`arrayclearing`](arrayclearing/Program.cs) | Manual clearing with `default`, plus `Array.Clear()` |
| Array IndexOf | [`arrayindexOf`](arrayindexOf/Program.cs) | Manual linear search, plus `Array.IndexOf()` (returns `-1` when not found) |
| Lists | [`list`](list/Program.cs) | `List<T>`, `.Add()`, `.RemoveAt()`, `.Count`, list vs array |
| Dictionaries | [`Dictionary`](Dictionary/Program.cs) | `Dictionary<TKey, TValue>`, `KeyValuePair`, `ElementAt()`, `TryGetValue()`, `ContainsKey()`, `Remove()` |
| Exercise – Odd & Even Split | [`exercise-oddEvenNumberSplit`](exercise-oddEvenNumberSplit/Program.cs) | Splitting 0–20 into two `List<int>` |
| Exercise – Array of Multiples | [`exercise-arrayOfMultiples`](exercise-arrayOfMultiples/Program.cs) | Filling an array with multiples of a number |

### 6. Functions & Methods
| Topic | Folder | What's inside |
|---|---|---|
| Functions Introduction | [`Function`](Function/Program.cs) | `Main()`, calling a function from the same class vs another class, `static` vs creating an instance |
| Void Functions | [`voidFunctions`](voidFunctions/Program.cs) | Functions that do an action and return nothing |
| Return Type Functions | [`returnTypeFunctions`](returnTypeFunctions/Program.cs) | Returning values, `Console.Title`, keeping one job per function, void vs return rule of thumb |
| Function Parameters | [`FunctionsParameters`](FunctionsParameters/Program.cs) | Passing arguments, reusable `ReadInt()` / `ReadStr()` input helpers |
| Optional Parameters | [`OptionalParameters`](OptionalParameters/Program.cs) | Default parameter values (`string name = "Joe"`, `int b = default`) |
| Named Parameters | [`namedParameters`](namedParameters/Program.cs) | Calling with `name: value` in any order |
| Out Parameters | [`outParameters`](outParameters/Program.cs) | Returning extra values with `out` (the TryParse pattern), `StringComparison.OrdinalIgnoreCase` |
| Out Parameter (Simpler) | [`outParameter(SIMPLER)`](outParameter%28SIMPLER%29/Program.cs) | Minimal `out` example, inline `out int x` declaration |
| Reference Parameters | [`referenceParameter`](referenceParameter/Program.cs) | `ref`, with a `ref` vs `out` comparison table |
| Exercise – Area of Triangle | [`exercise-areaOftriangle`](exercise-areaOftriangle/Program.cs) | Input helper + calculation function, avoiding integer division with `2.0` |
| Exercise – Sum of Int Array | [`exercise-sumOfIntArray`](exercise-sumOfIntArray/Program.cs) | Passing an array into a function and returning the total |

### 7. Exception Handling & Debugging
| Topic | Folder | What's inside |
|---|---|---|
| Exception Handling | [`exceptionHandling`](exceptionHandling/Program.cs) | What happens **without** handling: `FormatException` and `OverflowException` crash the program |
| Try & Catch | [`tryNcatch`](tryNcatch/Program.cs) | `try` / multiple `catch` blocks, ordering (general `Exception` last), retry loop |
| Print Error Messages | [`PrintErrorMessages`](PrintErrorMessages/Program.cs) | `catch (Exception e)` and `e.Message` |
| Exercise – Custom TryParse | [`exercise-customTryParse`](exercise-customTryParse/Program.cs) | Writing your own `TryParse` with `try/catch` + `out` |
| Debugging | [`Debugging`](Debugging/Program.cs) | Breakpoints, F5, Step Over (F10) |
| Debugging 2 | [`debugging2`](debugging2/Program.cs) | Step Into (F11) / Step Out (Shift + F11), Autos and Watch windows, changing values while debugging |

### 8. OOP – Structs, Classes & Encapsulation

> 🔒 **Encapsulation** (the first pillar of OOP) is covered across three folders: `ClassFields` (private fields + get/set methods), `ClassProperties` (the C# property way) and `accessModifiers` (the keywords, with `BankAccount` as a real example).

| Topic | Folder | What's inside |
|---|---|---|
| Struct Intro | [`structIntro`](structIntro/Program.cs) | First `struct`: fields, constructor, `this.field = param`, `new` |
| Structures | [`structures`](structures/Program.cs) | Building a struct from user input and returning it from a function |
| Classes | [`classes`](classes/Program.cs) | `class` vs `struct` (reference vs value type), multiple constructors, garbage collection, and what the left and right side of `Animal animal = new Dog()` each decide (4 combinations; easier to follow after section 9) |
| Class Functions | [`ClassFunctions`](ClassFunctions/Program.cs) | Passing an object's fields (or the whole object) into a function in `Program` |
| Class Functions 2 | [`ClassFunctions2`](ClassFunctions2/Program.cs) | Moving the method **inside** the class: `person.ReturnDetails()` |
| Class Fields | [`ClassFields`](ClassFields/Program.cs) | 🔒 **Encapsulation** part 1: `private` fields, getter/setter methods with validation, arrow `=>` methods |
| Class Properties | [`ClassProperties`](ClassProperties/Program.cs) | 🔒 **Encapsulation** part 2: properties with `get` / `set`, `value` keyword, auto-implemented properties, `private set`, `readonly` |
| ToString() & Equals() Override | [`ClassToStringFuncOverride`](ClassToStringFuncOverride/Program.cs) | Overriding `object.ToString()` and `Equals()`, first look at `is` / `as` |
| Class Constructors | [`ClassConstructors`](ClassConstructors/Program.cs) | Default constructor, constructor chaining `: this(...)`, object initializer `new Person { ... }` |
| Access Modifiers | [`accessModifiers`](accessModifiers/Program.cs) | 🔒 **Encapsulation** part 3: `public`, `private`, `protected`, `internal`, combined modifiers, defaults, plus a cheat sheet of the 4 OOP pillars with their keywords |

### 9. OOP – Inheritance, Polymorphism & Abstraction

> 🏛️ **The 4 pillars of OOP:** Encapsulation (section 8) · Inheritance (`inheritanceBasics`, `baseKeyword`) · Polymorphism (`virtualOverride`, `polymorphism`, `methodOverloading`) · Abstraction (`abstractClass`)

| Topic | Folder | What's inside |
|---|---|---|
| Inheritance Basics | [`inheritanceBasics`](inheritanceBasics/Program.cs) | Parent/child classes with `: Animal`, "is-a" vs "has-a", everything inherits from `object` |
| The `base` Keyword | [`baseKeyword`](baseKeyword/Program.cs) | `: base(...)` constructors, constructor run order, `base.ToString()` |
| Virtual & Override | [`virtualOverride`](virtualOverride/Program.cs) | `virtual` / `override`, inheritance chains, override vs overload |
| Method Overloading | [`methodOverloading`](methodOverloading/Program.cs) | Same name, different signature, implicit conversion, overloading vs optional parameters |
| Polymorphism | [`polymorphism`](polymorphism/Program.cs) | `List<Animal>` holding children, variable type vs real object type |
| Abstract Classes | [`abstractClass`](abstractClass/Program.cs) | `abstract class` / `abstract` methods with a `Shape` example, `List<Shape>`, and when to use a normal vs `virtual` vs `abstract` method |
| Sealed & Method Hiding | [`sealedAndMethodHiding`](sealedAndMethodHiding/Program.cs) | `sealed override`, `sealed class`, hiding with `new` and why it breaks polymorphism, the hidden default constructor |
| Upcasting & Downcasting | [`upcastDowncast`](upcastDowncast/Program.cs) | Why casting never creates a new object, implicit upcast, `(Type)` downcast, `InvalidCastException`, `as`, `is` pattern matching, upcast vs downcast summary |
| Static Members | [`staticMembers`](staticMembers/Program.cs) | Static fields/methods, `static class`, `const`, why `Main` needs static functions, rule of thumb for `void` vs return type and static vs instance |
| Exercise – Employee Payroll | [`exercise-employeeSalary`](exercise-employeeSalary/Program.cs) | Capstone: abstract `Employee`, `Manager` / `Developer` / `Intern`, total and highest pay, counting with `is` |

---

## 🗂️ Other Files
| File | Purpose |
|---|---|
| [`C# Syllabus Sequences.txt`](C%23%20Syllabus%20Sequences.txt) | The learning order this README follows |
| [`mindmap.png`](mindmap.png) | Visual overview of the topics |
| `C#Mastery.slnx` | Solution file that loads every topic project in Visual Studio |
| `ConsoleApp1/` | Empty Visual Studio template with no notes, not part of the solution. Safe to ignore |

---

## 🔜 What's Next
Possible topics after the OOP chapter:
- Interfaces (the natural next step after [`abstractClass`](abstractClass/Program.cs))
- Enums
- Generics
- LINQ
- File I/O
- `async` / `await`
