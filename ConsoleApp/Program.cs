using System;
using System.Collections.Generic;
using JonDou9000.TaskPlanner.Domain.Models;
using JonDou9000.TaskPlanner.Domain.Models.Enums;

namespace ConsoleApp
{
    internal static class Program
    {
        public static void Main(string[] args)
        {
            var workItems = new List<WorkItem>();

            Console.WriteLine("Введіть WorkItem. Для завершення введіть порожній рядок для Title.");

            while (true)
            {
                Console.Write("Title: ");
                string title = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(title)) break;

                Console.Write("Priority (None, Low, Medium, High, Urgent): ");
                Priority priorityValue = Enum.Parse<Priority>(Console.ReadLine(), true);

                Console.Write("DueDate (dd.MM.yyyy): ");
                DateTime dueDate = DateTime.ParseExact(Console.ReadLine(), "dd.MM.yyyy", null);

                workItems.Add(new WorkItem
                {
                    Title = title,
                    Priority = priorityValue,
                    DueDate = dueDate
                });

                Console.WriteLine();
            }
            var planner = new SimpleTaskPlanner();

            while (true)
            {
                Console.WriteLine("\nВиберіть критерій сортування:");
                Console.WriteLine("1 - За пріоритетом");
                Console.WriteLine("2 - По даті");
                Console.WriteLine("3 - За алфавітом");
                Console.WriteLine("0 - Вийти");
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine();

                if (choice == "0") break;

                switch (choice)
                {
                    case "1":
                        SimpleTaskPlanner.CurrentSortCriterion = "Priority";
                        break;
                    case "2":
                        SimpleTaskPlanner.CurrentSortCriterion = "DueDate";
                        break;
                    case "3":
                        SimpleTaskPlanner.CurrentSortCriterion = "Title";
                        break;
                }

                WorkItem[] sortedItems = planner.CreatePlan(workItems.ToArray());

                Console.WriteLine("\nРезультат:");
                foreach (var item in sortedItems)
                    Console.WriteLine($"{item.Priority}, {item.DueDate:dd.MM.yyyy}, {item.Title}");
            }
        }
    }
}
