using System.ComponentModel.DataAnnotations;

namespace Housekeepers.DTOs
{
    public class MaxFileSizeAttribute : ValidationAttribute
    {
        private readonly long _maxFileSize;

        public MaxFileSizeAttribute(long maxFileSize)
        {
            _maxFileSize = maxFileSize;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is IFormFile file)
            {
                if (file.Length > _maxFileSize)
                {
                    var maxSizeInMB = _maxFileSize / (1024 * 1024);
                    return new ValidationResult($"File size cannot exceed {maxSizeInMB}MB.");
                }
            }

            return ValidationResult.Success;
        }
    }
}
