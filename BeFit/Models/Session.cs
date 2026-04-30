using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class Session
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Data rozpoczęcia jest wymagana")]
        [Display(Name = "Początek sesji")]
        public DateTime Start { get; set; }

        [Required(ErrorMessage = "Data zakończenia jest wymagana")]
        [Display(Name = "Koniec sesji")]
        [ValidationDate]
        public DateTime End { get; set; }

        public string? UserId { get; set; }
        public IdentityUser? User { get; set; }
    }
}