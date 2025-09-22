using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TextCapitalizer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string inputPath = "./input.txt";
            string outputPath = "./output.txt";

            if (!File.Exists(inputPath))
            {
                Console.WriteLine("Input not found");
                return;
            }

            string content = File.ReadAllText(inputPath);
            string result = CapitalizeEachWord<string>(content);

            File.WriteAllText(outputPath, result);
            Console.WriteLine("Content has been written to output.txt");
        }
        static T CapitalizeEachWord<T>(T input) where T : class
        {
            if (input == null) return null;

            string text = input.ToString();
            string[] words = text.Split(' ');
            for (int i = 0; i < words.Length; i++)
            {
                if (!string.IsNullOrEmpty(words[i]))
                {
                    string rest = words[i].Length > 1 ? words[i].Substring(1) : "";
                    words[i] = char.ToUpper(words[i][0]) + rest;
                }
            }
            return string.Join(" ", words) as T;
        }
    }
}
