using ClinicManagement.ViewModels.Vaccine;

namespace ClinicManagement.ViewModels.Appointment
{
    public class AppointmentIndexViewModel
    {
        public List<AppointmentViewModel> Appointments { get; set; } = new();
        public List<VaccinationRecordViewModel> VaccinationRecords { get; set; } = new();
    }
}
