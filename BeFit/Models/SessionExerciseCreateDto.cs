using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class SessionExerciseCreateDto
    {
        [Required]
        [Display(Name = "Sesja treningowa")]
        public int TrainingSessionId { get; set; }

        [Required]
        [Display(Name = "Rodzaj ćwiczenia")]
        public int ExerciseTypeId { get; set; }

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
