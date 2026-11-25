namespace ClinicManagement.DTOs
{

    //public class VaccinationRecord
    //{
    //    public int Id { get; set; }
    //    public int AnimalId { get; set; }
    //    public Animal Animal { get; set; } = null!;
    //    public string VaccineName { get; set; } = null!;
    //    public DateTime ApplicationDate { get; set; }
    //    public DateTime? NextDoseDate { get; set; } // belki son aşıdır boş olabilir.
    //}
    public class CreateVaccinationRecordDto
    {
        public int AnimalId { get; set; }
        public string VaccineName { get; set; } = null!;
        public DateTime ApplicationDate { get; set; }
        public DateTime? NextDoseDate { get; set; } // belki son aşıdır boş olabilir.
    }

    // bu kısımda artık hayvanı değiştiremezsin. sadece aşıyı ve tarihleri değiştirebilirsin.
    public class UpdateVaccinationRecordDto
    {
        public int Id { get; set; }
        public string VaccineName { get; set; } = null!;
        public DateTime ApplicationDate { get; set; }
        public DateTime? NextDoseDate { get; set; } // belki son aşıdır boş olabilir.
    }
}
