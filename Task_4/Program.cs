using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Person(string name, int age)
    {
        if (string.IsNullOrWhiteSpace(name) || !Regex.IsMatch(name, @"^[A-Za-z0-9]+$") || name.Length > 50)
        {
            throw new ArgumentException("Invalid name.");
        }

        if (age < 1 || age > 100)
        {
            throw new ArgumentException("Invalid age.");
        }

        Name = name;
        Age = age;
    }

    public override string ToString()
    {
        return $"{Name} {Age}";
    }
}

public class NameComparator : IComparer<Person>
{
    public int Compare(Person x, Person y)
    {
        int result = x.Name.Length.CompareTo(y.Name.Length);
        if (result != 0)
            return result;

        char firstX = char.ToLower(x.Name[0]);
        char firstY = char.ToLower(y.Name[0]);
        return firstX.CompareTo(firstY);
    }
}

public class AgeComparator : IComparer<Person>
{
    public int Compare(Person x, Person y)
    {
        return x.Age.CompareTo(y.Age);
    }
}

public class Program
{
    public static void Main()
    {
        int n = int.Parse(Console.ReadLine());

        var nameComparator = new NameComparator();
        var ageComparator = new AgeComparator();

        SortedSet<Person> peopleByName = new SortedSet<Person>(nameComparator);
        SortedSet<Person> peopleByAge = new SortedSet<Person>(ageComparator);

        for (int i = 0; i < n; i++)
        {
            string[] info = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (info.Length != 2)
            {
                Console.WriteLine("Invalid input format.");
                continue;
            }

            string name = info[0];
            int age = int.Parse(info[1]);

            var person = new Person(name, age);
            peopleByName.Add(person);
            peopleByAge.Add(person);
        }

        foreach (var person in peopleByName)
        {
            Console.WriteLine(person);
        }

        foreach (var person in peopleByAge)
        {
            Console.WriteLine(person);
        }
    }
}
