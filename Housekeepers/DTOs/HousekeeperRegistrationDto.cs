using System.ComponentModel.DataAnnotations;

namespace Housekeepers.DTOs
{
    public class HousekeeperRegistrationDto
    {
        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Full name must be between 2 and 100 characters")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Age is required")]
        [Range(18, 65, ErrorMessage = "Age must be between 18 and 65")]
        [Display(Name = "Age")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        [StringLength(50)]
        [Display(Name = "Gender")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Please enter a valid phone number")]
        [StringLength(20)]
        [Display(Name = "Phone Number")]
        [RegularExpression(@"^\+?[0-9\s\-\(\)]+$", ErrorMessage = "Please enter a valid phone number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Display(Name = "Available on WhatsApp")]
        public bool OnWhatsApp { get; set; } = false;

        [Required(ErrorMessage = "Location is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Location must be between 3 and 100 characters")]
        [Display(Name = "Location")]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Service type is required")]
        [Display(Name = "Service Type")]
        public string ServiceType { get; set; } = string.Empty;

        [Display(Name = "Currently Available")]
        public bool IsAvailable { get; set; } = true;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(1500, MinimumLength = 50, ErrorMessage = "Description must be between 50 and 1500 characters")]
        [Display(Name = "About You")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Profile photo is required")]
        [Display(Name = "Profile Photo")]
        [DataType(DataType.Upload)]
        // Custom validation attribute for file upload
        [AllowedExtensions(new string[] { ".jpg", ".jpeg", ".png", ".gif" })]
        [MaxFileSize(5 * 1024 * 1024)] // 5MB
        public IFormFile ProfilePhoto { get; set; } = null!;

        [Display(Name = "I agree to the Terms and Conditions")]
        [Range(typeof(bool), "true", "true", ErrorMessage = "You must agree to the Terms and Conditions")]
        public bool AgreeToTerms { get; set; } = false;
    }
}
