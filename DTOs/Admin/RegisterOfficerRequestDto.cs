
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AgriConnectApi.DTOs.Admin
{
    public class RegisterOfficerRequestDto : IValidatableObject
    {
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, ErrorMessage =
            "Full name cannot exceed 100 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage =
            "Enter a valid email address.")]
        [StringLength(100, ErrorMessage =
            "Email cannot exceed 100 characters.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Employee number is required.")]
        [StringLength(30, ErrorMessage =
            "Employee number cannot exceed 30 characters.")]
        public string EmployeeNumber { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage =
            "Specialization cannot exceed 100 characters.")]
        public string? Specialization { get; set; }

        [StringLength(100, ErrorMessage =
            "District cannot exceed 100 characters.")]
        public string? District { get; set; }

        [StringLength(100, ErrorMessage =
            "Office cannot exceed 100 characters.")]
        public string? Office { get; set; }

        [Phone(ErrorMessage =
            "Enter a valid contact number.")]
        [StringLength(20, ErrorMessage =
            "Contact number cannot exceed 20 characters.")]
        public string? ContactNumber { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (string.IsNullOrWhiteSpace(FullName))
            {
                yield return new ValidationResult(
                    "Full name cannot contain only spaces.",
                    new[] { nameof(FullName) });
            }

            if (string.IsNullOrWhiteSpace(EmployeeNumber))
            {
                yield return new ValidationResult(
                    "Employee number cannot contain only spaces.",
                    new[] { nameof(EmployeeNumber) });
            }
        }
    }
}
