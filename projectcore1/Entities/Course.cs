using System.ComponentModel.DataAnnotations;

namespace projectcore1.Entities
{
    public class Course
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string CourseName { get; set; }
        [Required]
        public decimal CourseFees { get; set; }
        
        public string Duration { get; set; }
        [Required]
        public string TrainerName { get; set; }
        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public bool IsActive { get; set; }

    }
}
