using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class ValidationDate : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var session = (Session)validationContext.ObjectInstance;

            if (session.End <= session.Start)
            {
                return new ValidationResult("Data zakończenia musi być późniejsza niż data rozpoczęcia.");
            }

            return ValidationResult.Success;
        }
    }
}