using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_6
{
    public class User
    {
        private string _Name;
        private string _Email;
        public int Id { get; set; }
        public string Name { get {
            return _Name;
            } set{
                if (value.Length >= 3)
                    _Name = value;
                else
                    _Name = "invalid name";
            } }
        public string Email { get {
                return _Email;
            }
            set {
                if (value.Contains('@') && value.Contains('.'))
                    _Email = value;
                else
                    _Email = "invalid email";
            } }
        public List<TaskApp> Tasks { get; set; }

        public void AddTask(TaskApp task)
        {
            Tasks.Add(task);
        }

        public void RemoveTask(int taskId)
        {
            Tasks.RemoveAll(x => x.Id == taskId);
        }
        public List<TaskApp> ListAllTasks()
        {
            return Tasks;
        }
        public List<TaskApp> GetActiveTasks()
        {
            return Tasks.Where(x => x.Status == Status.Pending || x.Status == Status.InProgress).ToList();
        }
        public List<TaskApp> SearchByTitle(string searchKey)
        {
            
            return Tasks.Where(x => x.Title.ToLower().Contains(searchKey.ToLower())).ToList();
        }
        public List<TaskApp> SearchByStatus(Status status)
        {
            return Tasks.Where(x =>x.Status == status).ToList();
        }

        public User()
        {
            Tasks = new List<TaskApp>();
        }
    }
}
