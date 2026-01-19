using System.ComponentModel.DataAnnotations;

namespace Housekeepers.Models
{
    public class Housekeeper
    {
        public int HousekeeperID { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, Range(18, 65, ErrorMessage = "Age must be between 18 and 65")]
        [StringLength(100)]
        public int Age { get; set; }

        [Required]
        [StringLength(50)]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [Phone]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public bool OnWhatsApp { get; set; } = false;

        [Required]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;

        [Required]
        public string ServiceType { get; set; } = string.Empty; // Housekeeper, Gardener, Livestock Carer, etc.

        [Required]
        public bool IsAvailable { get; set; } = true;

        [Required]
        [StringLength(1500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string ProfilePhotoUrl { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
