namespace SimpleProject.Application.Models
{
    public class AddTaskRequestModel
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public int PersonId { get; set; }
    }
}
