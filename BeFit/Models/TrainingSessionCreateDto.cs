using System;
using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class TrainingSessionCreateDto
    {
        [Required]
        [Display(Name = "Początek treningu")]
        public DateTime StartTime { get; set; }

        [Required]
        [Display(Name = "Koniec treningu")]
        public DateTime EndTime { get; set; }
    }
}
