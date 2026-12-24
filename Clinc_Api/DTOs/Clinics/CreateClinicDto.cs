using System.ComponentModel.DataAnnotations;

namespace Clinc_Api.DTOs.Clinics
{
    public class CreateClinicDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = default!;

        [Required]
        [StringLength(100)]
        public string Specialty { get; set; } = default!;

        [Required]
        [StringLength(200)]
        public string Location { get; set; } = default!;

        [Required]
        [StringLength(20)]
        public string Phone { get; set; } = default!;
    }
}
