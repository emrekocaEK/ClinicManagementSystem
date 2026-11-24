using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.ViewModels.Service
{
    public class UpdateServiceViewModel
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Hizmet adı zorunludur.")]
        public string Name { get; set; } = string.Empty;

        [Range(0.01, float.MaxValue)]
        public float Price { get; set; }

        public string Description { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Duration { get; set; }

        public bool IsActive { get; set; }
    }
}
