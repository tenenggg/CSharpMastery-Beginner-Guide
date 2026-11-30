using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notes_of_Method_on_identifier_or_data_type
{
    internal class Program
    {
        static void Main(string[] args)
        {







            /*

                Each method has its own format—some are called on a variable (instance methods), 
                and some are called on string itself (static methods). You don't freely swap them back and forth between the two.

                    1. Why they aren't interchangeable
                       In C#, the way a method is defined (static vs. non-static) fixes how you call it:

                    - Built only for variables (instance):  message.Contains("o") works, while string.Contains("o") does not—Contains needs a specific string instance to search inside.
                    - Built only for string (static):       string.Concat("a", "b") or string.IsNullOrEmpty(msg) works, while msg.IsNullOrEmpty() does not.

                    2. The rare exception: same name, different job
                       A few names—like Equals or Format—exist in both forms, each with its own parameters and behavior:

                    - On variable:  a.Equals(b) compares a against b.
                    - On string:    string.Equals(a, b) compares two strings safely (even if a is null).

                When in doubt, type message. or string. in your editor and let IntelliSense show which methods belong to each.








                In C#, every method on string (System.String) and char (System.Char) has a fixed calling format—either on a variable/value (instance) or on the type name (static). Here is a practical breakdown of the main ones.

                    1. string Methods Called on a Variable (myString.Method(...))
                       Use these when acting on a specific string variable or literal.

                        - Checking & searching:     Contains, StartsWith, EndsWith, IndexOf, LastIndexOf, Any (LINQ)
                        - Transforming & trimming:  ToLower, ToLowerInvariant, ToUpper, ToUpperInvariant, Trim, TrimStart, TrimEnd, Replace, Substring, Remove, Insert, PadLeft, PadRight, Normalize
                        - Splitting & formatting:   Split, ToCharArray, Clone, GetHashCode, GetType, ToString
                        - Comparing:                Equals, CompareTo
                
                    2. string Methods Called on string (string.Method(...))
                        Use these when combining multiple values, checking for null/empty, or formatting without relying on a single instance.

                        - Null / whitespace checks:           string.IsNullOrEmpty(s), string.IsNullOrWhiteSpace(s)
                        - Combining & joining: s              tring.Concat(...), string.Join(separator, ...)
                        - Formatting & interpolation helpers: string.Format(...), string.Create(...)
                        - Comparing two strings safely:       string.Equals(a, b, ...), string.Compare(a, b, ...)

                    3. char Methods Called on a char Variable (myChar.Method(...))
                        Use these on a single character (such as message[i] or 'a').

                        - Comparing & ordering:     Equals, CompareTo
                        - Conversion & inspection:  ToString, GetHashCode, GetType

                    4. char Methods Called on char (char.Method(...))
                        Most character inspection and case helpers in C# are static methods on char, taking the character as an argument.

                        - Character type checks:    char.IsLetter(c), char.IsDigit(c), char.IsLetterOrDigit(c), char.IsWhiteSpace(c), char.IsUpper(c), char.IsLower(c), char.IsPunctuation(c), char.IsSymbol(c), char.IsNumber(c), char.IsControl(c)
                        - Case conversion:          char.ToUpper(c), char.ToUpperInvariant(c), char.ToLower(c), char.ToLowerInvariant(c)
                        - Parsing & comparing:      char.Parse(s), char.TryParse(s, out c), char.Equals(a, b)

                    5. Methods That Exist in Both Forms (Different Signatures)
                        A few names appear on both the type and the instance, taking different arguments:

                        - Equals:               a.Equals(b) vs. string.Equals(a, b) (and char.Equals(a, b))
                        - CompareTo / Compare:  a.CompareTo(b) (instance) vs. string.Compare(a, b) (static)
                        - ToLower / ToUpper:    s.ToLower() / c.ToLower() (instance on string, static on char) vs. char.ToLower(c) (static on char)






            */
        }
    }
}
