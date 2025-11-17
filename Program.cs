using Assignment_6;

User user1 = new User()
{
    Id = 1,
    Name = "Ali",
    Email = "ali@example.com"
};

TaskApp task1 = new HomeTask("title1", "description", new DateTime(2025, 12, 5),"room1");
TaskApp task2 = new WorkTask("title2", "description", new DateTime(2025, 12, 10), "company1");
TaskApp task3 = new StudyTask("test", "description!!!", new DateTime(2025, 12, 15), "subject1");
task3.MarkAsDone();
user1.AddTask(task1);
user1.AddTask(task2);
user1.AddTask(task3);


foreach (var task in user1.ListAllTasks())
{
    Console.WriteLine(task.print());
}