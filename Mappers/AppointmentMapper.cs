using ClinicManagement.DTOs;
using ClinicManagement.Enums;
using ClinicManagement.Models;
using ClinicManagement.Utility;
using ClinicManagement.ViewModels.Appointment;

namespace ClinicManagement.Mapper
{
    public static class AppointmentMapper
    {

        // diğer tarafta nullable olarak viewmodelde gösterildiği için bu kısımda ClinicId!.Value ile engellenmiştir.
        public static CreateAppointmentRequestDto ToRequestDto(
            CreateAppointmentViewModel model)
        {
            return new CreateAppointmentRequestDto
            {
                AnimalId = model.AnimalId!.Value,
                ClinicId = model.ClinicId!.Value,
                ServiceId = model.ServiceId!.Value,
                VeterinarianId = model.VeterinarianId!.Value,
                StartAt = model.StartAt!.Value
            };
        }



        public static AppointmentViewModel ToViewModel(Appointment appointment)
        {
            return new AppointmentViewModel
            {
                Id = appointment.Id,

                AnimalName = appointment.Animal.Name,

                VeterinarianName = appointment.Veterinarian.FullName,

                ServiceName = appointment.Service.Name,

                StartAt = TimeConverterUtility.ConvertToLocal(appointment.StartAt),
                EndAt = TimeConverterUtility.ConvertToLocal(appointment.EndAt),

                PriceAtBooking = Convert.ToDecimal(appointment.PriceAtBooking),

                State = appointment.State,

                StateText = appointment.State switch
                {
                    AppointmentStateEnum.Pending => "Onay Bekliyor",
                    AppointmentStateEnum.Confirmed => "Onaylandı",
                    AppointmentStateEnum.Rejected => "Reddedildi",
                    AppointmentStateEnum.Completed => "Tamamlandı",
                    AppointmentStateEnum.Cancelled => "İptal Edildi",
                    _ => "Bilinmiyor"
                },

                StateCssClass = appointment.State switch
                {
                    AppointmentStateEnum.Pending => "pending",
                    AppointmentStateEnum.Confirmed => "confirmed",
                    AppointmentStateEnum.Rejected => "rejected",
                    AppointmentStateEnum.Completed => "completed",
                    AppointmentStateEnum.Cancelled => "cancelled",
                    _ => "unknown"
                },

                ExaminationNote = appointment.ExaminationNote,

                RejectReason = appointment.RejectReason
            };
        }

        public static VeterinarianAppointmentViewModel ToVeterinarianManagementOption(
            Appointment appointment)
        {
            return new VeterinarianAppointmentViewModel
            {
                Id = appointment.Id,
                AnimalName = appointment.Animal.Name,
                ServiceName = appointment.Service.Name,

                StartAt = TimeConverterUtility.ConvertToLocal(appointment.StartAt),
                EndAt = TimeConverterUtility.ConvertToLocal(appointment.EndAt),

                PriceAtBooking = appointment.PriceAtBooking,
                State = appointment.State,
                ExaminationNote = appointment.ExaminationNote,
                RejectReason = appointment.RejectReason
            };
        }


    }
}
