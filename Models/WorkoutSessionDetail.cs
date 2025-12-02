using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace BeFit.Models
{
    public class WorkoutSessionDetail
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Workout Session")]
        public int WorkoutSessionId { get; set; }

        [ForeignKey("WorkoutSessionId")]
        public WorkoutSession? WorkoutSession { get; set; }

        [Required]
        [Display(Name = "Exercise")]
        public int ExerciseId { get; set; }

        [ForeignKey("ExerciseId")]
        public Exercise? Exercise { get; set; }

        [Required(ErrorMessage = "Weight is required.")]
        [Range(0.01, 1000, ErrorMessage = "Weight must be between 0.01 and 1000 kg.")]
        [Display(Name = "Weight (kg)")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Weight { get; set; }

        [Required(ErrorMessage = "Number of sets is required.")]
        [Range(1, 100, ErrorMessage = "Number of sets must be between 1 and 100.")]
        [Display(Name = "Number of Sets")]
        public int NumberOfSets { get; set; }

        [Required(ErrorMessage = "Repetitions is required.")]
        [Range(1, 1000, ErrorMessage = "Repetitions must be between 1 and 1000.")]
        [Display(Name = "Repetitions")]
        public int Repetitions { get; set; }

        public string? UserId { get; set; }

        [ForeignKey("UserId")]
        public IdentityUser? User { get; set; }
    }
}

