using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework5
{
    internal class Program
    {
        static void Main()
        {
            LinkedList<string> tasks = new LinkedList<string>();
            int choice;

            do
            {
                Console.WriteLine("\n--- TO-DO LIST MENU ---");
                Console.WriteLine("1. Insert Task");
                Console.WriteLine("2. Remove Task");
                Console.WriteLine("3. Display Tasks");
                Console.WriteLine("4. Find Task");
                Console.WriteLine("5. Sort Tasks");
                Console.WriteLine("6. Reverse Tasks");
                Console.WriteLine("7. Close");
                Console.Write("Enter your choice: ");
                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1: 
                        Console.Write("Enter task name: ");
                        string task = Console.ReadLine();
                        tasks.AddLast(task);
                        Console.WriteLine("Task added.");
                        break;

                    case 2: 
                        Console.Write("Enter task to remove: ");
                        string removeTask = Console.ReadLine();
                        if (tasks.Remove(removeTask))
                            Console.WriteLine("Task removed.");
                        else
                            Console.WriteLine("Task not found.");
                        break;

                    case 3: 
                        if (tasks.Count == 0)
                        {
                            Console.WriteLine("To-Do List is empty.");
                        }
                        else
                        {
                            Console.WriteLine("Tasks:");
                            foreach (string t in tasks)
                                Console.WriteLine("- " + t);
                        }
                        break;

                    case 4: 
                        Console.Write("Enter task to find: ");
                        string findTask = Console.ReadLine();
                        Console.WriteLine(tasks.Contains(findTask)
                            ? "Task found."
                            : "Task not found.");
                        break;

                    case 5:
                        List<string> sortedList = new List<string>(tasks);
                        sortedList.Sort();
                        tasks.Clear();
                        foreach (string t in sortedList)
                            tasks.AddLast(t);

                        Console.WriteLine("Tasks sorted.");
                        break;

                    case 6: 
                        LinkedList<string> reversed = new LinkedList<string>();
                        foreach (string t in tasks)
                            reversed.AddFirst(t);

                        tasks = reversed;
                        Console.WriteLine("Tasks reversed.");
                        break;
                }

            } while (choice != 7);

            Console.WriteLine("Program closed.");
        }
    }
}
