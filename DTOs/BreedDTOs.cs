using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.DTOs
{
    public class CreateBreedDto
    {
        [Required(ErrorMessage = "Irk adı zorunludur.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int SpeciesId { get; set; }
    }

    public class UpdateBreedDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Irk adı zorunludur.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int SpeciesId { get; set; }
    }
}
