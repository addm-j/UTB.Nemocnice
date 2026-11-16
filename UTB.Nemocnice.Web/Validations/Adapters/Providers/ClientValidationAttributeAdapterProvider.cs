using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.Extensions.Localization;
using UTB.Nemocnice.Domain.Validations;
using UTB.Nemocnice.Web.Validations.Adapters;

namespace UTB.Nemocnice.Web.Validations.Providers
{
    public class ClientValidationAttributeAdapterProvider : IValidationAttributeAdapterProvider
    {
        private readonly IValidationAttributeAdapterProvider _baseProvider = new ValidationAttributeAdapterProvider();

        public IAttributeAdapter? GetAttributeAdapter(ValidationAttribute attribute, IStringLocalizer? stringLocalizer)
        {
            if (attribute is FirstLetterUppercaseAttribute firstLetterUppercaseAttribute)
            {
                return new FirstLetterUppercaseAttributeAdapter(firstLetterUppercaseAttribute, stringLocalizer);
            }

            return _baseProvider.GetAttributeAdapter(attribute, stringLocalizer);
        }
    }
}
