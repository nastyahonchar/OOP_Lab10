using System;
using System.Collections.Generic;

public class Pet
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Kind { get; set; }

    public Pet(string name, int age, string kind)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 50 || !name.All(char.IsLetter))
            throw new InvalidOperationException("Invalid Operation!");

        if (age < 1 || age > 100)
            throw new InvalidOperationException("Invalid Operation!");

        if (string.IsNullOrWhiteSpace(kind) || kind.Length > 50 || !kind.All(char.IsLetter))
            throw new InvalidOperationException("Invalid Operation!");

        Name = name;
        Age = age;
        Kind = kind;
    }

    public override string ToString()
    {
        return $"{Name} {Age} {Kind}";
    }
}

public class Clinic
{
    public string Name { get; set; }
    private Pet[] rooms;

    public Clinic(string name, int roomCount)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 50 || !name.All(char.IsLetter))
            throw new InvalidOperationException("Invalid Operation!");

        if (roomCount % 2 == 0 || roomCount < 1 || roomCount > 101)
            throw new InvalidOperationException("Invalid Operation!");

        Name = name;
        rooms = new Pet[roomCount];
    }

    public bool Add(Pet pet)
    {
        int center = rooms.Length / 2;

        for (int i = 0; i <= center; i++)
        {
            int left = center - i;
            int right = center + i;

            if (left >= 0 && rooms[left] == null)
            {
                rooms[left] = pet;
                return true;
            }

            if (right < rooms.Length && rooms[right] == null)
            {
                rooms[right] = pet;
                return true;
            }
        }

        return false;
    }

    public bool Release()
    {
        int center = rooms.Length / 2;

        for (int i = center; i < rooms.Length; i++)
        {
            if (rooms[i] != null)
            {
                rooms[i] = null;
                return true;
            }
        }

        for (int i = 0; i < center; i++)
        {
            if (rooms[i] != null)
            {
                rooms[i] = null;
                return true;
            }
        }

        return false;
    }

    public bool HasEmptyRooms()
    {
        foreach (var room in rooms)
        {
            if (room == null)
                return true;
        }
        return false;
    }

    public void Print()
    {
        foreach (var room in rooms)
        {
            if (room == null) 
                Console.WriteLine("Room empty");
            else
                Console.WriteLine(room);
        }
    }

    public void Print(int roomNumber)
    {
        if (roomNumber < 1 || roomNumber > rooms.Length)
            throw new InvalidOperationException("Invalid Operation!");

        Pet room = rooms[roomNumber - 1];
        if (room == null) 
            Console.WriteLine("Room empty");
        else
            Console.WriteLine(room);
    }
}

public class Program
{
    public static void Main()
    {
        int n = int.Parse(Console.ReadLine());

        List<Pet> pets = new List<Pet>();
        List<Clinic> clinics = new List<Clinic>();

        for (int i = 0; i < n; i++)
        {
            string[] info = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string command = info[0];

            try
            {
                switch (command)
                {
                    case "Create":
                    {
                        string type = info[1];
                        if (type == "Pet")
                        {
                            string name = info[2];
                            int age = int.Parse(info[3]);
                            string kind = info[4];
                            pets.Add(new Pet(name, age, kind));
                        }
                        else if (type == "Clinic")
                        {
                            string name = info[2];
                            int rooms = int.Parse(info[3]);
                            clinics.Add(new Clinic(name, rooms));
                        }
                        break;
                    }

                    case "Add":
                    {
                        string petName = info[1];
                        string clinicName = info[2];

                        Pet pet = null;
                        foreach (var p in pets)
                        {
                            if (p.Name == petName)
                            {
                                pet = p;
                                break;
                            }
                        }

                        Clinic clinic = null;
                        foreach (var c in clinics)
                        {
                            if (c.Name == clinicName)
                            {
                                clinic = c;
                                break;
                            }
                        }

                        if (pet == null || clinic == null)
                            throw new InvalidOperationException("Invalid Operation!");

                        Console.WriteLine(clinic.Add(pet));
                        break;
                    }

                    case "Release":
                    {
                        string clinicName = info[1];
                        Clinic clinic = null;

                        foreach (var c in clinics)
                        {
                            if (c.Name == clinicName)
                            {
                                clinic = c;
                                break;
                            }
                        }

                        if (clinic == null)
                            throw new InvalidOperationException("Invalid Operation!");

                        Console.WriteLine(clinic.Release());
                        break;
                    }

                    case "HasEmptyRooms":
                    {
                        string clinicName = info[1];
                        Clinic clinic = null;

                        foreach (var c in clinics)
                        {
                            if (c.Name == clinicName)
                            {
                                clinic = c;
                                break;
                            }
                        }

                        if (clinic == null)
                            throw new InvalidOperationException("Invalid Operation!");

                        Console.WriteLine(clinic.HasEmptyRooms());
                        break;
                    }

                    case "Print":
                    {
                        string clinicName = info[1];
                        Clinic clinic = null;

                        foreach (var c in clinics)
                        {
                            if (c.Name == clinicName)
                            {
                                clinic = c;
                                break;
                            }
                        }

                        if (clinic == null)
                            throw new InvalidOperationException("Invalid Operation!");

                        if (info.Length == 3)
                        {
                            int room = int.Parse(info[2]);
                            clinic.Print(room);
                        }
                        else
                        {
                            clinic.Print();
                        }
                        break;
                    }

                    default:
                        throw new InvalidOperationException("Invalid Operation!");
                }
            }
            catch
            {
                Console.WriteLine("Invalid Operation!");
            }
        }
    }
}
