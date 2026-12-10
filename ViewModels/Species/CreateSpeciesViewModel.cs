using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.ViewModels.Species
{
    public class CreateSpeciesViewModel
    {
        [Required(ErrorMessage = "Tür adı zorunludur.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}
