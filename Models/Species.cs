using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Models
{
    [Index(nameof(Name), IsUnique = true)]
    public class Species
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
