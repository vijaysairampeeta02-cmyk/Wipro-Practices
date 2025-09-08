using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        // Take user input for the array
        Console.WriteLine("Enter the array elements without spaces (e.g., 12345):");
        string[] inputArray = Console.ReadLine().ToCharArray().Select(c => c.ToString()).ToArray();
        int[] array = Array.ConvertAll(inputArray, int.Parse);

        // Take user input for the number of rotation positions
        Console.WriteLine("Enter the number of rotation positions:");
        int rotationPositions = int.Parse(Console.ReadLine());

        // Rotate the array to the right
        int[] rotatedArray = RotateArray(array, rotationPositions);

        // Concatenate the rotated array into a single string
        string concatenatedString = string.Join(",", rotatedArray);

        // Reverse the concatenated string
        string reversedString = new string(concatenatedString.Reverse().ToArray());

        // Count occurrences of each digit in the reversed string
        Dictionary<char, int> digitCounts = CountDigits(reversedString);

        // Display results
        Console.WriteLine("Rotated Array: [" + string.Join(", ", rotatedArray) + "]");
        Console.WriteLine("Concatenated String: \"" + concatenatedString + "\"");
        Console.WriteLine("Reversed String: \"" + reversedString + "\"");
        Console.WriteLine("Digit Counts:");
        foreach (var pair in digitCounts)
        {
            Console.WriteLine($"{pair.Key}:{pair.Value}");
        }
    }

    static int[] RotateArray(int[] array, int positions)
    {
        int n = array.Length;
        positions %= n; // Handle cases where positions > length
        if (positions == 0) return array;

        int[] result = new int[n];
        for (int i = 0; i < n; i++)
        {
            result[(i + positions) % n] = array[i];
        }

        return result;
    }

    static Dictionary<char, int> CountDigits(string input)
    {
        Dictionary<char, int> digitCounts = new Dictionary<char, int>();
        foreach (char c in input)
        {
            if (char.IsDigit(c))
            {
                if (digitCounts.ContainsKey(c))
                    digitCounts[c]++;
                else
                    digitCounts[c] = 1;
            }
        }
        return digitCounts;
    }
}
