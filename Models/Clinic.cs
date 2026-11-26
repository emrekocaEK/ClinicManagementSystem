using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.Models
{
    public class Clinic
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Location { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ContactAddress { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
