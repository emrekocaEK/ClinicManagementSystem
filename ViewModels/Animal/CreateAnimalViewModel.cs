using System.ComponentModel.DataAnnotations;
using ClinicManagement.ViewModels.Breed;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicManagement.ViewModels.Animal
{
    public class CreateAnimalViewModel
    {
        [Required(ErrorMessage = "Hayvan adı zorunludur.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;


        [Required(ErrorMessage = "Tür seçmelisiniz.")]
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir tür seçin.")]
        public int SpeciesId { get; set; }


        // Irk bilinmiyor olabilir veya seçilen türün ırk listesi olmayabilir.
        public int BreedId { get; set; }


        [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
        [DataType(DataType.Date)]
        public DateTime Birth { get; set; }


        [Required(ErrorMessage = "Ağırlık zorunludur.")]
        [Range(0.01, float.MaxValue,
            ErrorMessage = "Ağırlık sıfırdan büyük olmalıdır.")]
        public float Weight { get; set; }


        public List<SelectListItem> Species { get; set; } = new();

        public List<BreedOptionViewModel> Breeds { get; set; } = new();
    }
}
