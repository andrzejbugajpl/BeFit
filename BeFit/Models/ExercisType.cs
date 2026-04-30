using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class ExercisType
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa jest wymagana")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Nazwa musi mieć od 2 do 100 znaków")]
        [Display(Name = "Nazwa")]
        public string Name { get; set; }
    }
}