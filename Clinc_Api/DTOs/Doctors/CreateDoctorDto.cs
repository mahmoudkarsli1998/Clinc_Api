using Clinc_Api.Entities;
using System.ComponentModel.DataAnnotations;

namespace Clinc_Api.DTOs.Doctors
{
    public class CreateDoctorDto
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = default!;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = default!;

        [Required]
        [StringLength(20)]
        public string Phone { get; set; } = default!;

        [EnumDataType(typeof(DoctorTitle))]
        public DoctorTitle Title { get; set; }

        [Range(0, 60)]
        public int YearsOfExperience { get; set; }

        public int ClinicId { get; set; }
    }
}
