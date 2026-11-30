using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace String_and_Char_Notes
{
    internal class Program
    {
        static void Main(string[] args)
        {



            // ==========================================
            // C# NOTES: string & char METHODS
            // ==========================================
            // Each method has its own calling format:
            // 1. Instance method -> called on a variable/value:  myVar.Method(...)
            // 2. Static method   -> called on the type name:    string.Method(...) or char.Method(...)
            // You cannot freely swap them back and forth.

            // ------------------------------------------
            // 1. string METHODS ON A VARIABLE (Instance)
            // Use when checking or changing a specific string variable
            // ------------------------------------------
            // Searching & checking : Contains, StartsWith, EndsWith, IndexOf, LastIndexOf
            // Changing & trimming  : ToLower, ToUpper, Trim, TrimStart, TrimEnd, Replace, Substring, Remove, Insert, PadLeft, PadRight
            // Splitting & converting : Split, ToCharArray, ToString
            // Comparing            : Equals, CompareTo

            // Example:
            // string msg = "Hello World";
            // bool hasWorld = msg.Contains("World"); // true
            // string clean = msg.Trim().ToLower();   // "hello world"


            // ------------------------------------------
            // 2. string METHODS ON 'string' (Static)
            // Use for null/empty checks, joining multiple strings, or formatting
            // ------------------------------------------
            // Null / whitespace : string.IsNullOrEmpty(s), string.IsNullOrWhiteSpace(s)
            // Combining         : string.Concat(...), string.Join(separator, ...)
            // Formatting        : string.Format(...)
            // Safe comparison   : string.Equals(a, b, ...), string.Compare(a, b, ...)

            // Example:
            // string? input = null;
            // bool empty = string.IsNullOrEmpty(input); // true (won't crash on null!)
            // string combined = string.Join(", ", "A", "B", "C"); // "A, B, C"


            // ------------------------------------------
            // 3. char METHODS ON A CHAR VARIABLE (Instance)
            // Used on a single character (like message[i] or 'w')
            // ------------------------------------------
            // Comparing   : Equals, CompareTo
            // Converting  : ToString

            // Example:
            // char ch = 'w';
            // bool isW = ch.Equals('w'); // true


            // ------------------------------------------
            // 4. char METHODS ON 'char' (Static)
            // Most char helpers take a char as an argument
            // ------------------------------------------
            // Type checks : char.IsLetter(c), char.IsDigit(c), char.IsLetterOrDigit(c),
            //               char.IsWhiteSpace(c), char.IsUpper(c), char.IsLower(c), char.IsPunctuation(c)
            // Case change : char.ToUpper(c), char.ToLower(c)
            // Parsing     : char.Parse(s), char.TryParse(s, out c)

            // Example:
            // char c = '7';
            // bool digit = char.IsDigit(c); // true


            // ------------------------------------------
            // 5. SAME NAME IN BOTH FORMS (Different parameters)
            // ------------------------------------------
            // Equals    -> a.Equals(b)         vs. string.Equals(a, b) / char.Equals(a, b)
            // Compare   -> a.CompareTo(b)      vs. string.Compare(a, b)
            // Tip: Type "msg." or "string." or "char." in your editor to see autocomplete options.
        }
    }
}
