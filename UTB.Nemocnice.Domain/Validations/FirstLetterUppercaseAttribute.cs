using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace UTB.Nemocnice.Domain.Validations
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public class FirstLetterUppercaseAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return ValidationResult.Success;
            }
            else if (value is string text)
            {
                if (text == string.Empty)
                    return ValidationResult.Success;

                char firstChar = text.First();
                if (char.IsLetter(firstChar) && char.IsUpper(firstChar))
                {
                    return ValidationResult.Success;
                }
                else
                {
                    return new ValidationResult($"Pole {validationContext.MemberName} musí začínat velkým písmenem.");
                }
            }
            else
            {
                throw new NotImplementedException($"Validace FirstLetterUppercaseAttribute není implementována pro typ: {value.GetType()}");
            }
        }
    }
}