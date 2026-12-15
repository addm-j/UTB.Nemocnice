using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using UTB.Nemocnice.Web.File.Adapters;

namespace UTB.Nemocnice.Web.File.Binders
{
    public class FileModelBinder : Microsoft.AspNetCore.Mvc.ModelBinding.IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            if (bindingContext == null)
            {
                throw new ArgumentNullException(nameof(bindingContext));
            }

            if (!bindingContext.HttpContext.Request.HasFormContentType)
            {
                bindingContext.Result = ModelBindingResult.Success(null);
                return Task.CompletedTask;
            }

            var formFile = bindingContext.HttpContext.Request.Form.Files.GetFile(bindingContext.ModelName);
            if (formFile != null && formFile.Length > 0)
            {
                bindingContext.Result = ModelBindingResult.Success(new FormFileAdapter(formFile));
            }
            else
            {
                bindingContext.Result = ModelBindingResult.Success(null);
            }

            return Task.CompletedTask;
        }
    }
}