using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.ViewModels.Breed
{
    public class CreateBreedViewModel
    {
        [Required(ErrorMessage = "Irk adı zorunludur.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int SpeciesId { get; set; }
    }
}
