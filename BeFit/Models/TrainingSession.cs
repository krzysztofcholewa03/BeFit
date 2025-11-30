using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class TrainingSession : IValidatableObject
    {
        public int Id { get; set; }

        // FK do użytkownika
        [Required]
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser? User { get; set; }

        [Required]
        [Display(Name = "Początek treningu")]
        public DateTime StartTime { get; set; }

        [Required]
        [Display(Name = "Koniec treningu")]
        public DateTime EndTime { get; set; }

        public ICollection<SessionExercise>? SessionExercises { get; set; }

        // Walidacja: koniec nie może być przed początkiem
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EndTime < StartTime)
            {
                yield return new ValidationResult(
                    "Data zakończenia nie może być wcześniejsza niż data rozpoczęcia.",
                    new[] { nameof(EndTime) });
            }
        }
    }
}
