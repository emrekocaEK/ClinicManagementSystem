
using ClinicManagement.Enums;

namespace ClinicManagement.Models
{
    public class SystemRecord
    {
        public int Id { get; set; }
        public string? EntityName { get; set; }
        public string Description { get; set; } = String.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public RecordTypeEnum Action { get; set;}
    }
}
