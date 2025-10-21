using System;
using System.Collections.Generic;

public class Person : IComparable<Person>
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Town { get; set; }

    public Person(string name, int age, string town)
    {
        if (!name.All(char.IsLetterOrDigit))
            throw new ArgumentException("Name must contain only letters or digits.");
        if (!town.All(char.IsLetterOrDigit))
            throw new ArgumentException("Town must contain only letters or digits.");
        if (age < 0)
            throw new ArgumentException("Age cannot be negative.");

        Name = name;
        Age = age;
        Town = town;
    }

    public int CompareTo(Person other)
    {
        int nameCompare = Name.CompareTo(other.Name);
        if (nameCompare != 0)
            return nameCompare;

        int ageCompare = Age.CompareTo(other.Age);
        if (ageCompare != 0)
            return ageCompare;

        return Town.CompareTo(other.Town);
    }
}

public class Program
{
    public static void Main()
    {
        List<Person> people = new List<Person>();

        while (true)
        {
            string input = Console.ReadLine().Trim();
            if (input == "END")
                break;

            string[] info = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (info.Length != 3)
            {
                Console.WriteLine("Invalid input format.");
                continue;
            }

            string name = info[0];
            int age = int.Parse(info[1]); 
            string town = info[2];

            try
            {
                people.Add(new Person(name, age, town));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Invalid person: {ex.Message}");
            }
        }

        int n = int.Parse(Console.ReadLine()); 
        if (n < 2 || n > 100 || n > people.Count)
        {
            Console.WriteLine("No matches");
            return;
        }

        Person target = people[n - 1];
        int matchingCount = 0;

        foreach (var person in people)
        {
            if (target.CompareTo(person) == 0)
                matchingCount++;
        }

        if (matchingCount == 1)
        {
            Console.WriteLine("No matches");
        }
        else
        {
            int total = people.Count;
            int notMatching = total - matchingCount;
            Console.WriteLine($"{matchingCount} {notMatching} {total}");
        }
    }
}