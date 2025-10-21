using System;
using System.Collections;
using System.Collections.Generic;

public class ListyIterator<T> : IEnumerable<T>
{
    private List<T> items;
    private int index;

    public ListyIterator(T[] elements)
    {
        items = new List<T>(elements);
        index = 0;
    }

    public bool Move()
    {
        if (HasNext())
        {
            index++;
            return true;
        }
        return false;
    }

    public bool HasNext()
    {
        return index + 1 < items.Count;
    }

    public void Print()
    {
        if (items.Count == 0)
        {
            throw new InvalidOperationException("Invalid Operation!");
        }

        Console.WriteLine(items[index]);
    }

    public void PrintAll()
    {
        if (items.Count == 0)
        {
            throw new InvalidOperationException("Invalid Operation!");
        }

        foreach (var item in this)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < items.Count; i++)
        {
            yield return items[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

class Program
{
    static void Main()
    {
        ListyIterator<string> listyIterator = null;
        int commandCount = 0;

        while (true)
        {
            string input = Console.ReadLine();

            if (input == "END")
            {
                break;
            }

            string[] info = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string command = info[0];

            try
            {
                switch (command)
                {
                    case "Create":
                        if (listyIterator != null)
                        {
                            Console.WriteLine("ListyIterator already created!");
                            break;
                        }
                        var elements = info.Skip(1).ToArray();
                        listyIterator = new ListyIterator<string>(elements);
                        break;

                    case "Move":
                        Console.WriteLine(listyIterator.Move());
                        break;

                    case "HasNext":
                        Console.WriteLine(listyIterator.HasNext());
                        break;

                    case "Print":
                        listyIterator.Print();
                        break;

                    case "PrintAll":
                        listyIterator.PrintAll();
                        break;

                    default:
                        throw new InvalidOperationException("Unknown command!");
                }

                commandCount++;

                if (commandCount > 100)
                {
                    Console.WriteLine("Command limit exceeded!");
                    break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}