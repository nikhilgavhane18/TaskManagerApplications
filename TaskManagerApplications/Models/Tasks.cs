using System.ComponentModel.DataAnnotations;

namespace TaskManagerApplications.Models
{
    public class Tasks
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        
        public enum CategoryType
        {
            Work,
            Personal,
            Other
        }
        public int CategoryId { get; set; }
        public string ApplicationUserId { get; set; }
    }
}
