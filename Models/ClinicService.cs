using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Models
{
    [Index(nameof(ClinicId), nameof(ServiceId), IsUnique = true)]
    public class ClinicService
    {
        public int Id { get; set; }

        public int ClinicId { get; set; }
        public Clinic Clinic { get; set; } = null!;

        public int ServiceId { get; set; }
        public Service Service { get; set; } = null!;
    }
}
