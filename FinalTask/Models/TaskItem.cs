using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalTask.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public Task_Priority Priority { get; set; }
        public Task_Status Status { get; set; }


        public int UserId { get; set; }
        public User User { get; set; }


        public int CategoryId { get; set; }
        public Category Category { get; set; }


        public DateTime Created { get; set; }
        public DateTime? Completed { get; set; }
    }

    public enum Task_Status { Pending = 0 , InProgress = 1 , Completed = 2}
    public enum Task_Priority { Low = 0 , Medium = 1 , High = 2 }
}
