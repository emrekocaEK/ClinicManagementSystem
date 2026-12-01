using ClinicManagement.ViewModels.Vaccine;

namespace ClinicManagement.ViewModels.Appointment
{
    public class AppointmentManagementViewModel
    {
        public List<VeterinarianAppointmentViewModel> ConfirmedAppointments { get; set; } = new();

        public List<VeterinarianAppointmentViewModel> PendingAppointments { get; set; } = new();

        public List<VeterinarianAppointmentViewModel> HistoryAppointments { get; set; } = new();

        public List<CreateVaccinationRecordViewModel> VaccinationRecords { get; set; } = new();
    }
}
