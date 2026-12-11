using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Random rnd = new Random();

        Console.Write("Enter first number: ");
        int n1 = int.Parse(Console.ReadLine());

        Console.Write("Enter second number: ");
        int n2 = int.Parse(Console.ReadLine());

        HashSet<int> setA = new HashSet<int>();
        HashSet<int> setB = new HashSet<int>();

        for (int i = 0; i < n1; i++)
        {
            setA.Add(rnd.Next(0, 10));
        }

        for (int i = 0; i < n2; i++)
        {
            setB.Add(rnd.Next(0, 10));
        }

        Console.WriteLine("\nSet A: {" + string.Join(", ", setA) + "}");
        Console.WriteLine("Set B: {" + string.Join(", ", setB) + "}");

        int choice;

        do
        {
            Console.WriteLine("\n--CHOOSE OPERATION--");
            Console.WriteLine("[1] Union");
            Console.WriteLine("[2] Intersection");
            Console.WriteLine("[3] Difference (A - B)");
            Console.WriteLine("[4] Symmetric Difference");
            Console.WriteLine("[5] Exit");
            Console.Write("Enter your choice: ");

            choice = int.Parse(Console.ReadLine());

            HashSet<int> result = new HashSet<int>(setA);

            switch (choice)
            {
                case 1:
                    result.UnionWith(setB);
                    Console.WriteLine("Union: {" + string.Join(", ", result) + "}");
                    break;

                case 2:
                    result.IntersectWith(setB);
                    Console.WriteLine("Intersection: {" + string.Join(", ", result) + "}");
                    break;

                case 3:
                    result.ExceptWith(setB);
                    Console.WriteLine("Difference (A - B): {" + string.Join(", ", result) + "}");
                    break;

                case 4:
                    result.SymmetricExceptWith(setB);
                    Console.WriteLine("Symmetric Difference: {" + string.Join(", ", result) + "}");
                    break;

                case 5:
                    Console.WriteLine("Program terminated.");
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }

        } while (choice != 5);
    }
}


