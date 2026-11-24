using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.ViewModels.Service
{
    public class CreateServiceViewModel
    {
        [Required(ErrorMessage = "Hizmet adı zorunludur.")]
        public string Name { get; set; } = string.Empty;

        [Range(0.01, float.MaxValue,
            ErrorMessage = "Fiyat sıfırdan büyük olmalıdır.")]
        public float Price { get; set; }

        public string Description { get; set; } = string.Empty;

        [Range(1, int.MaxValue,
            ErrorMessage = "Süre en az 1 dakika olmalıdır.")]
        public int Duration { get; set; }
    }
}
