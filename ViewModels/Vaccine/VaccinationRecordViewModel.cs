namespace ClinicManagement.ViewModels.Vaccine
{
    public class VaccinationRecordViewModel
    {
        public int Id { get; set; }

        public string AnimalName { get; set; } = string.Empty;
        public string VeterinarianName { get; set; } = string.Empty;
        public string VaccineName { get; set; } = string.Empty;
        public DateTime ApplicationDate { get; set; }
        public DateTime? NextDoseDate { get; set; }
    }
}
