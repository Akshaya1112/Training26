using ConsoleApp2;
using System;
namespace ConsoleApp2
{
    public class Solution
    {
       
        public bool IsValid(string s) =>
        s.Contains("()") || s.Contains("[]") || s.Contains("{}")
        ? IsValid(s.Replace("()", "").Replace("[]", "").Replace("{}", ""))
        : s.Length == 0; }
    
    }
public class Program
{
    static void Main(string[] args)
    {
        Solution solution = new Solution();
        string input = Console.ReadLine();
        bool isValid = solution.IsValid(input);
        Console.WriteLine($"Is the string \"{input}\" valid? {isValid}");
    }
}
