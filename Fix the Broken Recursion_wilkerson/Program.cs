using System;

class Program
{
    /// <summary>
    /// Fixed string reversal using recursion.
    /// Bugs fixed:
    /// 1. Base case now returns empty string instead of null to prevent NullReferenceException
    /// 2. Added null input handling to avoid ArgumentNullException
    /// 3. Proper recursive case that builds the reversed string correctly
    /// </summary>
    static string Reverse(string s)
    {
        // Handle null input
        if (s == null)
            return null;

        // Base case: empty string returns empty string (not null!)
        if (s.Length == 0)
            return string.Empty;

        // Recursive case: reverse the rest and append the first character
        char first = s[0];
        string rest = s.Substring(1);
        return Reverse(rest) + first;
    }

    static void Main()
    {
        // Test case 1: Normal string
        string test1 = "hello";
        string result1 = Reverse(test1);
        Console.WriteLine($"Reverse(\"{test1}\") = \"{result1}\"");

        // Test case 2: Palindrome
        string test2 = "racecar";
        string result2 = Reverse(test2);
        Console.WriteLine($"Reverse(\"{test2}\") = \"{result2}\"");

        // Test case 3: Empty string
        string test3 = "";
        string result3 = Reverse(test3);
        Console.WriteLine($"Reverse(\"{test3}\") = \"{result3}\"");

        // Test case 4: Single character
        string test4 = "a";
        string result4 = Reverse(test4);
        Console.WriteLine($"Reverse(\"{test4}\") = \"{result4}\"");

        // Test case 5: Null input
        string test5 = null;
        string result5 = Reverse(test5);
        Console.WriteLine($"Reverse(null) = {(result5 == null ? "null" : "\"" + result5 + "\"")}");

        // Test case 6: String with spaces
        string test6 = "hello world";
        string result6 = Reverse(test6);
        Console.WriteLine($"Reverse(\"{test6}\") = \"{result6}\"");
    }
}