using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CentreFormation.ModelBinding;

public sealed class FlexibleDecimalModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        var type = context.Metadata.ModelType;
        return type == typeof(decimal) || type == typeof(decimal?)
            ? new FlexibleDecimalModelBinder()
            : null;
    }
}
