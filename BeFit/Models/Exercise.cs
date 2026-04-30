using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class Exercise
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Waga jest wymagana")]
        [Range(0, 500, ErrorMessage = "Waga musi być między 0 a 500 kg")]
        [Display(Name = "Obciążenie (kg)")]
        public int Weight { get; set; }

        [Required(ErrorMessage = "Liczba serii jest wymagana")]
        [Range(1, 100, ErrorMessage = "Liczba serii musi być między 1 a 100")]
        [Display(Name = "Liczba serii")]
        public int NumOfSeries { get; set; }

        [Required(ErrorMessage = "Liczba powtórzeń jest wymagana")]
        [Range(1, 500, ErrorMessage = "Liczba powtórzeń musi być między 1 a 500")]
        [Display(Name = "Liczba powtórzeń")]
        public int NumOfReps { get; set; }

        [Display(Name = "Typ ćwiczenia")]
        public int ExerciseTypeId { get; set; }
        [Display(Name = "Typ ćwiczenia")]
        public virtual ExercisType? ExerciseType { get; set; }

        [Display(Name = "Sesja treningowa")]
        public int SessionId { get; set; }
        [Display(Name = "Sesja treningowa")]
        public virtual Session? Session { get; set; }
    }
}