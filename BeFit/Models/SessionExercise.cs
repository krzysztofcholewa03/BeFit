using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class SessionExercise
    {
        public int Id { get; set; }

        // FK do użytkownika
        [Required]
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser? User { get; set; }

        [Required]
        [Display(Name = "Sesja treningowa")]
        public int TrainingSessionId { get; set; }
        public TrainingSession? TrainingSession { get; set; }

        [Required]
        [Display(Name = "Rodzaj ćwiczenia")]
        public int ExerciseTypeId { get; set; }
        public ExerciseType? ExerciseType { get; set; }

        [Range(0, 1000)]
        [Display(Name = "Obciążenie [kg]")]
        public decimal Weight { get; set; }

        [Range(1, 100)]
        [Display(Name = "Serie")]
        public int Sets { get; set; }

        [Range(1, 100)]
        [Display(Name = "Powtórzenia")]
        public int Reps { get; set; }
    }
}
