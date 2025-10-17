using System;
using System.Diagnostics;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        // Original array
        int[] instaCompress = new int[] { 3, 3, 3, 3, 3, 3, 3, 3, 3, 3 };

        // Using built-in Sum method
        Stopwatch stopwatch1 = Stopwatch.StartNew();
        int builtInSum = instaCompress.Sum();
        stopwatch1.Stop();
        Console.WriteLine($"Built-in Sum: {builtInSum}, Time: {stopwatch1.ElapsedTicks} ticks");

        // Using manual foreach loop
        Stopwatch stopwatch2 = Stopwatch.StartNew();
        int manualSum = 0;
        foreach (int i in instaCompress)
        {
            manualSum += i;
        }
        stopwatch2.Stop();
        Console.WriteLine($"Manual foreach Sum: {manualSum}, Time: {stopwatch2.ElapsedTicks} ticks");

        // Using custom getSome method
        Stopwatch stopwatch3 = Stopwatch.StartNew();
        int customSum = getSome(instaCompress);
        stopwatch3.Stop();
        Console.WriteLine($"Custom getSome Sum: {customSum}, Time: {stopwatch3.ElapsedTicks} ticks");

        // Testing with a different array
        int[] instaCompress2 = new int[] { 10, 20, 30, 40, 50, 60, 70, 80 };
        int newSum = getSome(instaCompress2);
        Console.WriteLine($"Custom getSome with new array: {newSum}");
    }

    // Custom method to compress and sum an array
    private static int getSome(int[] instaCompress)
    {
        int totalValue = 0;
        foreach (int i in instaCompress)
        {
            totalValue += i;
        }
        return totalValue;
    }
}