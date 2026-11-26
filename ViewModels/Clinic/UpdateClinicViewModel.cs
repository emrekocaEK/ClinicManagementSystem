using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.ViewModels.Clinic
{
    public class UpdateClinicViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Klinik adı zorunludur.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Konum bilgisi zorunludur.")]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "İletişim adresi zorunludur.")]
        [StringLength(250)]
        public string ContactAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
        public string Telephone { get; set; } = string.Empty;
    }
}
