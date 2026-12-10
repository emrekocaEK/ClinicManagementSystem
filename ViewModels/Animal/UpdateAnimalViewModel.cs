using ClinicManagement.ViewModels.Breed;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.ViewModels.Animal
{
    public class UpdateAnimalViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hayvan adı zorunludur.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tür seçmelisiniz.")]
        [Range(1, int.MaxValue)]
        public int? SpeciesId { get; set; }

        [Required(ErrorMessage = "Irk seçmelisiniz.")]
        [Range(1, int.MaxValue)]
        public int? BreedId { get; set; }

        [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
        [DataType(DataType.Date)]
        public DateTime? Birth { get; set; }

        [Required(ErrorMessage = "Ağırlık zorunludur.")]
        [Range(0.01, float.MaxValue)]
        public float? Weight { get; set; }

        // Dropdown seçenekleri
        public List<SelectListItem> Species { get; set; } = new();
        public List<BreedOptionViewModel> Breeds { get; set; } = new();
    }
}
