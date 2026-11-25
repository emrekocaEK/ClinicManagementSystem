using Microsoft.EntityFrameworkCore;
using System.Xml.Linq;

namespace ClinicManagement.Models
{

    [Index(nameof(UserId), IsUnique = true)]
    public class Veterinarian
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public string FullName { get; set; } = string.Empty;// direkt kullanıcının adı soyadına buradan bakalım tablo birleştirmeyelim.
        public int ProfessionId { get; set; }
        public string ProfessionName { get; set; } = null!;
        public Profession Profession { get; set; } = null!;
        public string LicenseNumber { get; set; } = null!;
        public int ClinicId { get; set; } // tek bir kliniğe bağlı olacağından içine yerleştirdik.
        public Clinic Clinic { get; set; } = null!;
    }
}
