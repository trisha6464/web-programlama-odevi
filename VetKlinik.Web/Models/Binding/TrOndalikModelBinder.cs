using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace VetKlinik.Web.Models.Binding;

public sealed class TrOndalikModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var modelType = context.Metadata.ModelType;
        if (modelType == typeof(decimal) || modelType == typeof(decimal?)
            || modelType == typeof(double) || modelType == typeof(double?))
        {
            return new TrOndalikModelBinder(modelType);
        }

        return null;
    }
}

public sealed class TrOndalikModelBinder : IModelBinder
{
    private readonly Type _modelType;

    public TrOndalikModelBinder(Type modelType)
    {
        _modelType = modelType;
    }

    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var modelName = bindingContext.ModelName;
        var valueProviderResult = bindingContext.ValueProvider.GetValue(modelName);

        if (valueProviderResult == ValueProviderResult.None)
        {
            return Task.CompletedTask;
        }

        bindingContext.ModelState.SetModelValue(modelName, valueProviderResult);
        var hamDeger = valueProviderResult.FirstValue;

        if (string.IsNullOrWhiteSpace(hamDeger))
        {
            if (Nullable.GetUnderlyingType(_modelType) is not null)
            {
                bindingContext.Result = ModelBindingResult.Success(null);
            }
            return Task.CompletedTask;
        }

        var normalize = SayiyiNormalizeEt(hamDeger.Trim());

        if (_modelType == typeof(decimal) || _modelType == typeof(decimal?))
        {
            if (decimal.TryParse(normalize, NumberStyles.Number, CultureInfo.InvariantCulture, out var dec))
            {
                bindingContext.Result = ModelBindingResult.Success(dec);
                return Task.CompletedTask;
            }
        }
        else if (_modelType == typeof(double) || _modelType == typeof(double?))
        {
            if (double.TryParse(normalize, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var dbl)
                && !double.IsNaN(dbl)
                && !double.IsInfinity(dbl))
            {
                bindingContext.Result = ModelBindingResult.Success(dbl);
                return Task.CompletedTask;
            }
        }

        bindingContext.ModelState.TryAddModelError(modelName, "Geçerli bir sayısal değer giriniz.");
        return Task.CompletedTask;
    }

    private static string SayiyiNormalizeEt(string deger)
    {
        var virgulIndex = deger.LastIndexOf(',');
        var noktaIndex = deger.LastIndexOf('.');

        if (virgulIndex >= 0 && noktaIndex >= 0)
        {
            // Hangisi sondaysa o ondalık ayırıcıdır (ör. 1.250,50 -> 1250.50)
            return virgulIndex > noktaIndex
                ? deger.Replace(".", string.Empty).Replace(',', '.')
                : deger.Replace(",", string.Empty);
        }

        if (virgulIndex >= 0)
        {
            return deger.Replace(',', '.');
        }

        return deger;
    }
}
