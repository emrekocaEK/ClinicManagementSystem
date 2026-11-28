using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.DTOs
{
    
    public class CreateAppointmentRequestDto
    {
        [Range(1, int.MaxValue)]
        public int AnimalId { get; set; }

        [Range(1, int.MaxValue)]
        public int ClinicId { get; set; }

        [Range(1, int.MaxValue)]
        public int VeterinarianId { get; set; }

        [Range(1, int.MaxValue)]
        public int ServiceId { get; set; }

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
