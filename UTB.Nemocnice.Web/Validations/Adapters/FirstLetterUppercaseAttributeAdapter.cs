using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.Extensions.Localization;
using UTB.Nemocnice.Domain.Validations;

namespace UTB.Nemocnice.Web.Validations.Adapters
{
    public class FirstLetterUppercaseAttributeAdapter : AttributeAdapterBase<FirstLetterUppercaseAttribute>
    {
        public FirstLetterUppercaseAttributeAdapter(FirstLetterUppercaseAttribute attribute, IStringLocalizer? stringLocalizer)
            : base(attribute, stringLocalizer)
        {
        }

        public override void AddValidation(ClientModelValidationContext context)
        {
            if (context == null)
            {
                throw new System.ArgumentNullException(nameof(context));
            }

            MergeAttribute(context.Attributes, "data-val", "true");
            MergeAttribute(context.Attributes, "data-val-firstletteruppercase", GetErrorMessage(context));
        }

        public override string GetErrorMessage(ModelValidationContextBase validationContext)
        {
            return Attribute.ErrorMessage ?? $"Pole {validationContext.ModelMetadata.DisplayName ?? validationContext.ModelMetadata.Name} musí začínat velkým písmenem.";
        }
    }
}