using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace VetKlinik.Web.Models.Validation;

[AttributeUsage(AttributeTargets.Property)]
public sealed class BugunVeyaGecmisTarihAttribute : ValidationAttribute, IClientModelValidator
{
    public BugunVeyaGecmisTarihAttribute()
    {
        ErrorMessage = "Tarih bugünden ileri bir tarih olamaz.";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        if (value is DateTime tarih && tarih.Date > DateTime.Today)
        {
            return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
        }

        return ValidationResult.Success;
    }

    public void AddValidation(ClientModelValidationContext context)
    {
        MergeAttribute(context.Attributes, "data-val", "true");
        MergeAttribute(context.Attributes, "data-val-gecmistarih", FormatErrorMessage(context.ModelMetadata.GetDisplayName()));
        MergeAttribute(context.Attributes, "data-val-gecmistarih-bugun", DateTime.Today.ToString("yyyy-MM-dd"));
    }

    private static void MergeAttribute(IDictionary<string, string> attributes, string key, string value)
    {
        if (!attributes.ContainsKey(key))
        {
            attributes.Add(key, value);
        }
    }
}

[AttributeUsage(AttributeTargets.Property)]
public sealed class BugunVeyaGelecekTarihAttribute : ValidationAttribute, IClientModelValidator
{
    public BugunVeyaGelecekTarihAttribute()
    {
        ErrorMessage = "Geçmiş bir tarih seçilemez.";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        if (value is DateTime tarih && tarih.Date < DateTime.Today)
        {
            return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
        }

        return ValidationResult.Success;
    }

    public void AddValidation(ClientModelValidationContext context)
    {
        MergeAttribute(context.Attributes, "data-val", "true");
        MergeAttribute(context.Attributes, "data-val-gelecektarih", FormatErrorMessage(context.ModelMetadata.GetDisplayName()));
        MergeAttribute(context.Attributes, "data-val-gelecektarih-bugun", DateTime.Today.ToString("yyyy-MM-dd"));
    }

    private static void MergeAttribute(IDictionary<string, string> attributes, string key, string value)
    {
        if (!attributes.ContainsKey(key))
        {
            attributes.Add(key, value);
        }
    }
}

[AttributeUsage(AttributeTargets.Property)]
public sealed class SonrakiTarihAttribute : ValidationAttribute, IClientModelValidator
{
    public string BaslangicOzellikAdi { get; }

    public SonrakiTarihAttribute(string baslangicOzellikAdi)
    {
        BaslangicOzellikAdi = baslangicOzellikAdi;
        ErrorMessage = "Sonraki doz tarihi, yapıldığı tarihten sonra olmalıdır.";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        var baslangicProp = validationContext.ObjectType.GetProperty(BaslangicOzellikAdi);
        if (baslangicProp is null)
        {
            return ValidationResult.Success;
        }

        var baslangicDeger = baslangicProp.GetValue(validationContext.ObjectInstance);
        if (value is DateTime bitis && baslangicDeger is DateTime baslangic && bitis.Date <= baslangic.Date)
        {
            return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
        }

        return ValidationResult.Success;
    }

    public void AddValidation(ClientModelValidationContext context)
    {
        MergeAttribute(context.Attributes, "data-val", "true");
        MergeAttribute(context.Attributes, "data-val-sonrakitarih", FormatErrorMessage(context.ModelMetadata.GetDisplayName()));
        MergeAttribute(context.Attributes, "data-val-sonrakitarih-baslangic", BaslangicOzellikAdi);
    }

    private static void MergeAttribute(IDictionary<string, string> attributes, string key, string value)
    {
        if (!attributes.ContainsKey(key))
        {
            attributes.Add(key, value);
        }
    }
}
