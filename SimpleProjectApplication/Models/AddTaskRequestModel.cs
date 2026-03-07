namespace SimpleProject.Application.Models
{
    public class AddTaskRequestModel
    {
        internal static string title;
        internal static string description;
        internal static DateTime? dueDate;

        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public int PersonId { get; set; }
    }
}
