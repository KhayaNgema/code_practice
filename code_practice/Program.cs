using System;
using System.Collections.Generic;
using System.Linq;


class Program
{
    //static void Main()
    //{
    //    Console.WriteLine("DUPLICATES REMOVER!!!");

    //    Console.Write("Enter numbers with duplicates separated by spaces:");

    //    String input = Console.ReadLine();

    //    //Check if user typed something
    //    if(string.IsNullOrWhiteSpace(input))
    //    {
    //        Console.WriteLine("You did not type anything.");
    //        Console.ReadLine();
    //        return;
    //    }

    //    //Split input by space and try to convert to int
    //    string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    //    List<int> numbers = new List<int>();


    //    //Convert string to numbers
    //    foreach(string part in parts)
    //    {
    //        if(int.TryParse(part, out int num))
    //        {
    //            numbers.Add(num);
    //        }
    //        else
    //        {
    //            Console.WriteLine($"'{part}' is not a number, I skipped it.");
    //        }
    //    }

    //    if(numbers.Count == 0)
    //    {
    //        Console.WriteLine("No valid numbers found.");
    //        Console.ReadLine();
    //        return;
    //    }

    //    Console.WriteLine("\nOriginal:" + string.Join(", ", numbers));

    //    //Remove duplicates using HashSet

    //    List<int> noDuplicates = numbers.Distinct().ToList();

    //    Console.WriteLine("No duplicates:" + string.Join(", ", noDuplicates));
    //    Console.WriteLine($"Removed {numbers.Count - noDuplicates.Count} duplicate(s)");
    //    Console.ReadLine();
        
    //}

    //static void Main()
    //{
    //    int buns = 5;
    //    buns++;

    //    for (int i =100; i >= 5; i--)
    //    {
    //        Console.WriteLine(i);
    //    }
    //}

    //static void Main()
    //{
    //    Console.WriteLine("CHECK IF ITS PRIME NUMBER");
    //    Console.Write("Enter a number to check if it's prime:");

    //    string input = Console.ReadLine();

    //    if(!int.TryParse(input, out int number))
    //    {
    //        Console.WriteLine("This is not a number");
    //    }

    //    if(IsPrime(number))
    //    {
    //        Console.WriteLine($"{number} is a prime number.");
    //        Console.ReadLine();
    //        return;
    //    }
    //    else
    //    {
    //        Console.WriteLine($"{number} is not a prme number");
    //        Console.ReadLine();
    //        return;
    //    }
    //}

    //static bool IsPrime(int n)
    //{
    //    if (n <= 1)
    //        return false;

    //    if (n <= 3)
    //        return true;

    //    if (n % 2 == 0 || n % 3 == 0)
    //        return false;

    //    //Check from 5 to square root of n

    //    for(int i = 5; i <= Math.Sqrt(n); i+= 6)
    //    {
    //        if (n % 1 == 0 || n % (i + 2) == 0)
    //            return false;
    //    }


    //    return true;
    //}

    static void Main()
    {
        Console.WriteLine("DUPLICATES REMOVER");
        Console.Write("Enter ticket numbers separated by space(e.g 101 102 101 103 102):");

        string input = Console.ReadLine();

        //Check is there's anything typed.
        if(string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("You didn't type anything.");
            Console.ReadLine();
            return;
        }

        //Let's ry to convert to int

        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        List<int> numbers = new List<int>();

        foreach(string part in parts)
        {
            if(int.TryParse(part, out int num))
            {
                numbers.Add(num);
            }
            else
            {
                Console.WriteLine($"'{part}' is not a number so, I skipped it.");
            }
        }

        //Let's check if there are any numbers in the input list

        if(numbers.Count == 0)
        {
            Console.WriteLine("No valid numbers found");
            Console.ReadLine();
            return;
        }

        Console.WriteLine("\nOrginal tickets:" + string.Join(", ", numbers));

        //Let's remove the duplicates

        List<int> noDuplicates = numbers.Distinct().ToList();

        Console.WriteLine("Cleaned:" + string.Join(", ", noDuplicates));

        List<int> uniqueTickets = noDuplicates;

        Console.WriteLine($"Unique tickets: {uniqueTickets.Count}");

        if(uniqueTickets.Count > 10)
        {
            Console.WriteLine("ESCALATE TO L2 - Too many tickets");
            Console.ReadLine();
            return;
        }
        else if(uniqueTickets.Count < 10)
        {
            Console.WriteLine("OK - Team can handle");
        }
    }
}