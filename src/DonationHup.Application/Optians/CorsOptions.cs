using System.ComponentModel.DataAnnotations;

namespace DonationHup.Application.Optians
{
    public class CorsOptions : IValidatableObject
    {
        public const string SectionName = "Cors";
        public const string PolicyName = "DonationHubCors";

        public string[] AllowedOrigins { get; set; } = Array.Empty<string>();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (AllowedOrigins.Length == 0)
            {
                yield return new ValidationResult("Cors:AllowedOrigins must contain at least one origin.", new[] { nameof(AllowedOrigins) });
                yield break;
            }

            foreach (var origin in AllowedOrigins)
            {
                var valid = Uri.TryCreate(origin, UriKind.Absolute, out var uri)
                    && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
                    && uri.AbsolutePath == "/";

                if (!valid || origin == "*")
                    yield return new ValidationResult($"'{origin}' is not a valid origin.", new[] { nameof(AllowedOrigins) });
            }
        }
    }
}
