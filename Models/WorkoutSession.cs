using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace BeFit.Models
{
    public class WorkoutSession
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Start date/time is required.")]
        [Display(Name = "Start Date/Time")]
        [DataType(DataType.DateTime)]
        public DateTime StartDateTime { get; set; }

        [Display(Name = "End Date/Time")]
        [DataType(DataType.DateTime)]
        public DateTime? EndDateTime { get; set; }

        public string? UserId { get; set; }

        [ForeignKey("UserId")]
        public IdentityUser? User { get; set; }

        public ICollection<WorkoutSessionDetail> WorkoutSessionDetails { get; set; } = new List<WorkoutSessionDetail>();

        [NotMapped]
        [Display(Name = "Duration")]
        public TimeSpan? Duration => EndDateTime.HasValue ? EndDateTime.Value - StartDateTime : null;
    }
}

