// Given two strings s and t, return true if t is an anagram of s, and false otherwise.

using System.Linq;

namespace TwoStringReturnTrueIfAnagram
{
    public class ReturnTrueIfAnagram
    {
        static void Main(string[] args)
        {
            // Input to check for anagram
            Anagram("anagram", "nagaram");
            Anagram("rat", "car");
            Anagram("listen", "silent");
            Anagram("debit card", "bad credit");                        
        }

        static void Anagram(string s, string t)
        {
            bool result = IsAnagram(s, t); // var for anagram T or F
            Console.WriteLine($"IsAnagram(\"{s}\", \"{t}\") = {result}"); // Print out
        }
        // Method to determin if an anagram
        static bool IsAnagram(string s, string t) 
        {            
            // Remove spaces and convert to lowercase for case-insensitive comparison
            string sClean = new string(s.Where(c => !char.IsWhiteSpace(c)).ToArray()).ToLower();
            string tClean = new string(t.Where(c => !char.IsWhiteSpace(c)).ToArray()).ToLower();

            if (sClean.Length != tClean.Length) // Check the string again after space and capitlization is removed
                return false; // different lenght, not anagram after cleaning

            // Convert character and compare
            char[] sArray = sClean.ToCharArray();
            char[] tArray = tClean.ToCharArray();
            
            // sort array 
            Array.Sort(sArray);
            Array.Sort(tArray);

            return new string(sArray) == new string(tArray); // return true if string is anagram
        }
    }
}
