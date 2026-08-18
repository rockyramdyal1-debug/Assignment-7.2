// Given a string s, reverse only all the vowels in the string and return it.

using System.Collections.Generic;

namespace ReverseOnlyVowelsInTheString
{
    public class OnlyVowelsInTheString
    {
        static void Main(string[] args)
        {
            // Input 1 string variable 
            string s = "hello";
            Console.WriteLine($"Original: {s}");
            Console.WriteLine($"Reversed vowels: {ReverseVowels(s)}"); // Call the reverse vowel method

            // Input 2 string variable
            s = "Antidisestablishmentarianism";
            Console.WriteLine($"\nOriginal: {s}");
            Console.WriteLine($"Reversed vowels: {ReverseVowels(s)}");                       
        }
        // Defines the method of reverse vowel
        static string ReverseVowels(string s)
        {
            if (string.IsNullOrEmpty(s)) return s; // chcks if empty 

            char[] chars = s.ToCharArray(); // convert the string to a character
            int left = 0, right = s.Length - 1; // Two pointer one start at the left, other right
            string vowels = "aeiouAEIOU"; // Define what a vowel is

            // run loop 
            while (left < right) 
            {
                while (left < right && !vowels.Contains(chars[left])) left++; // Move left until a vowel is found
                while (left < right && !vowels.Contains(chars[right])) right--; // Moves right until a vowel is found

                if (left < right) // keeps loop from swapping back to original spot
                {
                    char temp = chars[left]; // temp store for vowel
                    chars[left] = chars[right]; // swap vowels
                    chars[right] = temp; // store swap vowels
                    left++; // point move left 
                    right--; // pointer move right
                }
            }

            return new string(chars); // retruns a string with swap vowels
        }
    }
}
