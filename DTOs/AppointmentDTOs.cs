using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.DTOs
{
    // sadece ilk kısmı yapay zekadan oluşturulmuştur. örnek olması adına
    public class CreateAppointmentRequestDto
    {
        [Required]
        public int AnimalId { get; set; }
        [Required]
        public int VeterinarianId { get; set; }
        [Required]
        public int ServiceId { get; set; }
        [Required]
        public DateTime StartAt { get; set; }
    }

    public class ExaminationAppointmentDto
    {
        [Required]
        public int Id { get; set; }

        public string? Examination_Note { get; set; }
    }

    public class RejectAppointmentDto
    {
        [Required]
        public int Id { get; set; }
        public string? Reject_Reason { get; set; }
    }



}
