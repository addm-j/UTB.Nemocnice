using System;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using UTB.Nemocnice.Domain.Interfaces;
using UTB.Nemocnice.Web.File.Binders;

namespace UTB.Nemocnice.Web.File.Providers
{
    public class FileModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder? GetBinder(ModelBinderProviderContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            if (context.Metadata.ModelType == typeof(IFile))
            {
                return new BinderTypeModelBinder(typeof(FileModelBinder));
            }

            return null;
        }
    }
}