
using System.ComponentModel.DataAnnotations;

namespace AgriConnectApi.DTOs.Admin
{
    public class AdminUserFilterDto : IValidatableObject
    {
        [StringLength(100)]
        public string? Search { get; set; }

        public string? Role { get; set; }

        public bool? IsActive { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (string.IsNullOrWhiteSpace(Role))
            {
                yield break;
            }

            var validRoles = new[]
            {
                "Farmer",
                "Supplier",
                "Agricultural_Officer",
                "Admin"
            };

            if (!validRoles.Contains(
                Role.Trim(),
                StringComparer.OrdinalIgnoreCase))
            {
                yield return new ValidationResult(
                    "Invalid user role.",
                    new[] { nameof(Role) });
            }
        }
    }
}
