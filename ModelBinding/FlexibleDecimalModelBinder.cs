using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CentreFormation.ModelBinding;

public sealed class FlexibleDecimalModelBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var valueResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
        if (valueResult == ValueProviderResult.None)
        {
            return Task.CompletedTask;
        }

        bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueResult);
        var value = valueResult.FirstValue;
        if (string.IsNullOrWhiteSpace(value))
        {
            if (bindingContext.ModelMetadata.IsReferenceOrNullableType)
            {
                bindingContext.Result = ModelBindingResult.Success(null);
            }
            else
            {
                bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, "La valeur est obligatoire.");
            }

            return Task.CompletedTask;
        }

        const NumberStyles styles = NumberStyles.Number;
        if (decimal.TryParse(value, styles, valueResult.Culture, out var nombre)
            || decimal.TryParse(value, styles, CultureInfo.InvariantCulture, out nombre))
        {
            bindingContext.Result = ModelBindingResult.Success(nombre);
        }
        else
        {
            bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, "Saisissez un montant valide.");
        }

        return Task.CompletedTask;
    }
}
