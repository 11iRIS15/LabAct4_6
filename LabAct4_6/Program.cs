using System;
using System.Collections.Generic;
using System.Linq;

class Activity6
{
    static void Main()
    {
        List<string> cities = new List<string>();
        Console.WriteLine("Enter city names (type 'exit' to finish):");

        while (true)
        {
            string city = Console.ReadLine();
            if (city.ToLower() == "exit")
                break;
            cities.Add(city);
        }

        var uniqueCities = cities.Distinct().ToList();
        uniqueCities.Sort();

        Console.WriteLine("\nCities (Alphabetical, No Duplicates):");
        foreach (string c in uniqueCities)
            Console.WriteLine(c);
    }
}
