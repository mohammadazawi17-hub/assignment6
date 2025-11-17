using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_6
{ 
    public enum Status {
            Pending,
            InProgress,
            Done
        }
    public abstract class TaskApp
    {
        private static int nextId = 1;
        private string _Title;
        
        private DateTime? _DueDate;
       
        public int Id { get; }
        public string Title { get {
            return _Title;
            } set {
                if (value.Length > 0)
                    _Title = value;
            } }
        public string Description { get; set; }

        public DateTime? DueDate { get {
                return _DueDate;
            } set {
                if (value < DateTime.Now)
                    _DueDate = null;
                else
                    _DueDate = value;
            } }

        public Status Status { get; set; }
        

        public void MarkAsDone()
        {
            Status = Status.Done;
        }

        public virtual string print()
        {
            
            return $"Id: {Id} | Title: {Title} | Description: {Description} | Due Date: {DueDate.Value.ToString("dd-MM-yyyy")} | Status: {Status}";

        }
        public TaskApp(string title, string description, DateTime dueDate) 
        {
            Id = nextId++;
            Title = title;
            Description = description;
            DueDate = dueDate;
            Status = Status.Pending;
        }
      
    }
}
