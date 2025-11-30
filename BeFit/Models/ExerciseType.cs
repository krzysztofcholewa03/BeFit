using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class ExerciseType
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "Nazwa ćwiczenia musi mieć od 3 do 100 znaków.")]
        [Display(
            Name = "Nazwa ćwiczenia",
            Description = "Np. Wyciskanie sztangi na ławce poziomej, Przysiad ze sztangą itp."
        )]
        public string Name { get; set; } = string.Empty;

        public ICollection<SessionExercise>? SessionExercises { get; set; }
    }
}
