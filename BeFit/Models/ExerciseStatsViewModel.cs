using System;

namespace BeFit.Models
{
    public class ExerciseStatsViewModel
    {
        // Nazwa ćwiczenia (np. Przysiad ze sztangą)
        public string ExerciseName { get; set; } = string.Empty;

        // Ile razy to ćwiczenie pojawiło się w SessionExercises
        // w ciągu ostatnich 4 tygodni
        public int PerformedCount { get; set; }

        // Łączna liczba powtórzeń: suma (serie * powtórzenia) po wszystkich wpisach
        public int TotalReps { get; set; }

        // Średnie obciążenie (waga) dla tego ćwiczenia
        public decimal AverageWeight { get; set; }

        // Maksymalne obciążenie dla tego ćwiczenia
        public decimal MaxWeight { get; set; }
    }
}
