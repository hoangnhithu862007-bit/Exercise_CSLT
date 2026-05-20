using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_CSLT.Lesson_6
{
    // Creare a random iteger values array, then create fuctions that:
    //1. To calculate average value of array elements
    internal class Part_1
    {
        public static double CalculateAverage(int[] array)
        {
            if (array == null || array.Length == 0)
                throw new ArgumentException("Array cannot be null or empty.");
            double sum = 0;
            foreach (int num in array)
            {
                sum += num;
            }
            return sum / array.Length;
        }
        //2.To test if an array contains a specific value 
        public static bool ContainsValue(int[] array, int value)
        {
            if (array == null)
                throw new ArgumentException("Array cannot be null.");
            foreach (int num in array)
            {
                if (num == value)
                    return true;
            }
            return false;
        }
        //3.To find the index of an array element
        public static int FindIndex(int[] array, int value)
        {
            if (array == null)
                throw new ArgumentException("Array cannot be null.");
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == value)
                    return i;
            }
            return -1; // Return -1 if the value is not found
        }
        //4.To remove a specific element from an array 
        public static int[] RemoveElement(int[] array, int value)
        {
            if (array == null)
                throw new ArgumentException("Array cannot be null.");
            int index = FindIndex(array, value);
            if (index == -1)
                return array; // Return the original array if the value is not found
            int[] newArray = new int[array.Length - 1];
            for (int i = 0, j = 0; i < array.Length; i++)
            {
                if (i == index)
                    continue;
                newArray[j++] = array[i];
            }
            return newArray;
        }
        //5.To find the maximum and minimum values in an array
       public static (int max, int min) FindMaxMin(int[] array)
        {
            if (array == null || array.Length == 0)
                throw new ArgumentException("Array cannot be null or empty.");
            int max = array[0];
            int min = array[0];
            foreach (int num in array)
            {
                if (num > max)
                    max = num;
                if (num < min)
                    min = num;
            }
            return (max, min);
        }
        //6.To reserve an array of integer values 
        public static int[] ReverseArray(int[] array)
        {
            if (array == null)
                throw new ArgumentException("Array cannot be null.");
            int[] reversedArray = new int[array.Length];
            for (int i = 0; i < array.Length; i++)
            {
                reversedArray[i] = array[array.Length - 1 - i];
            }
            return reversedArray;
        }
        //7.To find duplicate values in an array of values 
        public static List<int> FindDuplicates(int[] array)
        {
            if (array == null)
                throw new ArgumentException("Array cannot be null.");
            HashSet<int> seen = new HashSet<int>();
            List<int> duplicates = new List<int>();
            foreach (int num in array)
            {
                if (seen.Contains(num) && !duplicates.Contains(num))
                {
                    duplicates.Add(num);
                }
                else
                {
                    seen.Add(num);
                }
            }
            return duplicates;
        }
        //8.To remove duplicate values from an array 
        public static int[] RemoveDuplicates(int[] array)
        {
            if (array == null)
                throw new ArgumentException("Array cannot be null.");
            HashSet<int> uniqueValues = new HashSet<int>(array);
            int[] result = new int[uniqueValues.Count];
            uniqueValues.CopyTo(result);
            return result;
        }
    }
}
    
    