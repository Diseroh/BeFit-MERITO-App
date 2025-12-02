using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class Exercise
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Exercise name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Exercise name must be between 2 and 100 characters.")]
        [Display(Name = "Exercise Name")]
        public string Name { get; set; } = string.Empty;

        public ICollection<WorkoutSessionDetail> WorkoutSessionDetails { get; set; } = new List<WorkoutSessionDetail>();
    }
}

