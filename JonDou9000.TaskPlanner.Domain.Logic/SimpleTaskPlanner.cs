using NUnit.Framework.Internal.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JonDou9000.TaskPlanner.Domain.Models
{
    public class SimpleTaskPlanner
    {
        // Поточний критерій сортування: "Priority", "DueDate" або "Title"
        public static string CurrentSortCriterion { get; set; } = "Priority";

        public WorkItem[] CreatePlan(WorkItem[] items)
        {
            var itemsAsList = items.ToList();
            itemsAsList.Sort(CompareWorkItems);
            return itemsAsList.ToArray();
        }

        private static int CompareWorkItems(WorkItem firstItem, WorkItem secondItem)
        {
            int result = 0;

            switch (CurrentSortCriterion)
            {
                case "Priority":
                    result = firstItem.Priority.CompareTo(secondItem.Priority);
                    if (result != 0) return result;
                    result = firstItem.DueDate.CompareTo(secondItem.DueDate);
                    if (result != 0) return result;
                    return string.Compare(firstItem.Title, secondItem.Title, StringComparison.OrdinalIgnoreCase);

                case "DueDate":
                    result = firstItem.DueDate.CompareTo(secondItem.DueDate);
                    if (result != 0) return result;
                    result = firstItem.Priority.CompareTo(secondItem.Priority);
                    if (result != 0) return result;
                    return string.Compare(firstItem.Title, secondItem.Title, StringComparison.OrdinalIgnoreCase);

                case "Title":
                    result = string.Compare(firstItem.Title, secondItem.Title, StringComparison.OrdinalIgnoreCase);
                    if (result != 0) return result;
                    result = firstItem.Priority.CompareTo(secondItem.Priority);
                    if (result != 0) return result;
                    return firstItem.DueDate.CompareTo(secondItem.DueDate);

                default:
                    return 0;
            }
        }
    }
}