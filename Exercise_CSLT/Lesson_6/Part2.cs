using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_CSLT.Lesson_6
{
    internal class Part2
    {
        public static void Main()
        {
            //1 Requests 10 integers from the user and orders them by implementing the bubble sort algorithm
            Console.WriteLine("Enter 10 integers:");
            int[] numbers = new int[10];
            for (int i = 0; i < numbers.Length; i++)

            {
                Console.WriteLine($" Enter integer {i + 1}/10 :");
                numbers[i] = int.Parse(Console.ReadLine());
                while (!int.TryParse(Console.ReadLine(), out numbers[i]))
                {
                    Console.Write("Invalid input. Enter an integer: ");
                }
            }
            Console.WriteLine("Ordered array: " + string.Join(", ", numbers));
            Console.WriteLine();
        }
        //2.Request a sentence from the user, then ask to enter a word. Search if the word appears in the phrase using the linear search algorithm.
        public static void Main(string[] args)
        {
            Console.Write("Enter a sentence: ");
            string sentence = Console.ReadLine();

            Console.Write("Enter a word to search for: ");
            string targetWord = Console.ReadLine();

            char[] delimiters = { ' ', '.', ',', '!', '?', ';', ':' };
            string[] words = sentence.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

            static int LinearSearch(string[] array, string target)
            {
                for (int i = 0; i < array.Length; i++)
                {
                    if (array[i].Equals(target, StringComparison.OrdinalIgnoreCase))
                    {
                        return i; // Return the index of the found word
                    }
                }
                return -1; // Return -1 if the word is not found
            }

            int index = LinearSearch(words, targetWord);
            
            if (index != -1)
            {
                Console.WriteLine("Word found at position: " + index);
            }
            else
            {
                Console.WriteLine("Word not found.");
            }
        }
    }
}