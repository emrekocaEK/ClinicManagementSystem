using ClinicManagement.DTOs;
using ClinicManagement.ViewModels.Appointment;

namespace ClinicManagement.Mapper
{
    public static class AppointmentMapper
    {
        public static CreateAppointmentRequestDto ToRequestDto(
            CreateAppointmentViewModel model)
        {
            return new CreateAppointmentRequestDto
            {
                AnimalId = model.AnimalId!.Value,
                ServiceId = model.ServiceId!.Value,
                VeterinarianId = model.VeterinarianId!.Value,
                StartAt = model.StartAt!.Value
            };
        }
    }
}
