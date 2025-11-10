namespace SimpleProjectDomain
{
    public class Task
    {
        public int Id { get; private set; } // primary key
        public string Title { get; private set; }
        public string Description { get; private set; }
        public DateTime? DueDate { get; private set; }
        public bool IsCompleted { get; private set; }
        public int PersonId { get; private set; } //foreign key
        public Person Person { get; private set; }
        public Task()
        { 
        }
        public Task(int id, string title, string description, DateTime dueDate)
        {
            Id = id;
            Title = title;
            Description = description;
            DueDate = dueDate;
            IsCompleted = false;
        }

        public Task(string title, string description, DateTime dueDate)
        {
            Title = title;
            Description = description;
            DueDate = dueDate;
        }
    }

}
