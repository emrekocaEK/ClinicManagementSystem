using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.DTOs
{
    public class CreateSpeciesDto
    {
        [Required(ErrorMessage = "Tür adı zorunludur.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
    }

    public class UpdateSpeciesDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tür adı zorunludur.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}
