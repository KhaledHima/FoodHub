using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace FoodHub.Validation
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public partial class EgyptianPhoneAttribute : ValidationAttribute, IClientModelValidator
    {
        [GeneratedRegex(@"^01[0125]\d{8}$")]
        private static partial Regex PhoneRegex();

        public EgyptianPhoneAttribute()
            : base("{0} must be a valid Egyptian mobile number (e.g. 01012345678).")
        {
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not string phone || string.IsNullOrWhiteSpace(phone))
            {
                return ValidationResult.Success;
            }

            var digits = phone.Replace(" ", "").Replace("-", "");
            return PhoneRegex().IsMatch(digits)
                ? ValidationResult.Success
                : new ValidationResult(FormatErrorMessage(validationContext.DisplayName), [validationContext.MemberName!]);
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            Merge(context.Attributes, "data-val", "true");
            Merge(context.Attributes, "data-val-egphone", FormatErrorMessage(context.ModelMetadata.GetDisplayName()));
        }

        private static void Merge(IDictionary<string, string> attributes, string key, string value)
        {
            if (!attributes.ContainsKey(key))
            {
                attributes.Add(key, value);
            }
        }
    }
}
