using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int>();
        bool run = true;

        while (run)
        {
            Console.WriteLine("\nMain Menu");
            Console.WriteLine("P - Print numbers");
            Console.WriteLine("A - Add a number");
            Console.WriteLine("M - Display mean of the numbers");
            Console.WriteLine("S - Display the smallest number");
            Console.WriteLine("L - Display the largest number");
            Console.WriteLine("F - Find a number");
            Console.WriteLine("C - Clear the whole list");
            Console.WriteLine("Q - Quit");

            Console.Write("Enter your choice: ");
            string choice = Console.ReadLine().ToLower();

            if (choice == "p")
            {
                if (numbers.Count == 0)
                {
                    Console.WriteLine("[] - List is empty");
                }
                else
                {
                    Console.Write("[ ");
                    for (int i = 0; i < numbers.Count; i++)
                        Console.Write(numbers[i] + " ");
                    Console.WriteLine("]");
                }
            }

            else if (choice == "a")
            {
                bool addMore = true;

                while (addMore)
                {
                    Console.Write("Enter a number: ");
                    int num = Convert.ToInt32(Console.ReadLine());

                    bool exists = false;
                    for (int i = 0; i < numbers.Count; i++)
                    {
                        if (numbers[i] == num)
                        {
                            exists = true;
                            break;
                        }
                    }

                    if (!exists)
                    {
                        numbers.Add(num);
                        Console.WriteLine("Number added");
                    }
                    else
                    {
                        Console.WriteLine("Duplicate not allowed");
                    }

                    Console.Write("Add another? (y/n): ");
                    string again = Console.ReadLine().ToLower();
                    if (again != "y")
                        addMore = false;
                }
            }

            else if (choice == "m")
            {
                if (numbers.Count == 0)
                {
                    Console.WriteLine("No data to calculate mean");
                }
                else
                {
                    int sum = 0;
                    for (int i = 0; i < numbers.Count; i++)
                        sum += numbers[i];

                    double mean = (double)sum / numbers.Count;
                    Console.WriteLine("Mean = " + mean);
                }
            }

            else if (choice == "s")
            {
                if (numbers.Count == 0)
                {
                    Console.WriteLine("No data");
                }
                else
                {
                    int smallest = numbers[0];
                    for (int i = 1; i < numbers.Count; i++)
                        if (numbers[i] < smallest)
                            smallest = numbers[i];

                    Console.WriteLine("Smallest number = " + smallest);
                }
            }

            else if (choice == "l")
            {
                if (numbers.Count == 0)
                {
                    Console.WriteLine("No data");
                }
                else
                {
                    int largest = numbers[0];
                    for (int i = 1; i < numbers.Count; i++)
                        if (numbers[i] > largest)
                            largest = numbers[i];

                    Console.WriteLine("Largest number = " + largest);
                }
            }

            else if (choice == "f")
            {
                Console.Write("Enter number to find: ");
                int target = Convert.ToInt32(Console.ReadLine());
                bool found = false;

                for (int i = 0; i < numbers.Count; i++)
                {
                    if (numbers[i] == target)
                    {
                        Console.WriteLine("Found at index " + i);
                        found = true;
                        break;
                    }
                }

                if (!found)
                    Console.WriteLine("Number not found");
            }

            else if (choice == "c")
            {
                numbers.Clear();
                Console.WriteLine("List cleared");
            }

            else if (choice == "q")
            {
                Console.WriteLine("Goodbye");
                run = false;
            }

            else
            {
                Console.WriteLine("Invalid choice");
            }
        }
    }
}
