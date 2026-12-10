using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.ViewModels.Species
{
    public class UpdateSpeciesViewModel
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tür adı zorunludur.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}
