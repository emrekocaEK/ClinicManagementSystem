using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Models
{

    [Index(nameof(Name),nameof(SpeciesId), IsUnique = true)]
    public class Breed
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int SpeciesId { get; set; }
        public Species Species { get; set; } = null!;
    }
}
