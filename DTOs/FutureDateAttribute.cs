using System.ComponentModel.DataAnnotations;

namespace InlämningsUppgiftWebApi.DTOs
{
    public class FutureDateAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTime date)
            {
                if (date < DateTime.Now)
                {
                    return new ValidationResult("Date cannot be in the past.");
                }
            }

            return ValidationResult.Success;
        }



    }
}
