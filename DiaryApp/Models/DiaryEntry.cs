using System.ComponentModel.DataAnnotations;

namespace DiaryApp.Models
{
    public class DiaryEntry
    {
        [Key]
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Give your day a title!")] 
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 100 characters long!")]
        public string Title { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Please add some content to your day journal!")] 
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Content must be between 10 and 500 characters long!")]
        public string Content { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Please add a date to your day journal!")]
        [DataType(DataType.Date)]
         public DateTime CreatedOn { get; set; } = DateTime.Now;
    }
}