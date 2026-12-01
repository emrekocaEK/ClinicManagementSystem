namespace ClinicManagement.Models
{
    public class VaccinationRecord
    {
        public int Id { get; set; }

        public int AnimalId { get; set; }
        public Animal Animal { get; set; } = null!;

        public int VeterinarianId { get; set; }
        public Veterinarian Veterinarian { get; set; } = null!;

        public int? AppointmentId { get; set; }
        public Appointment? Appointment { get; set; }

        public string VaccineName { get; set; } = null!;
        public DateTime ApplicationDate { get; set; }
        public DateTime? NextDoseDate { get; set; } // belki son aşıdır boş olabilir.
    }
}
