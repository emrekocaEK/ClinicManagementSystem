using ClinicManagement.Models;
using ClinicManagement.Services;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace ClinicManagement.Mcp.Tools
{
    [McpServerToolType]
    public static class AppointmentTools
    {
        [McpServerTool(Name = "uygun_saatler")]
        [Description("Seçilen klinik, hizmet ve tarih için belirtilen tarihteki uygun randevu saatlerini ve veterinerleri getirir.")]
        public static async Task<string> GetAvailableTimeSlots(
            [Description("Kliniğin veritabanı ID değeri")] int clinicId,
            [Description("Hizmetin veritabanı ID değeri")] int serviceId,
            [Description("Randevu tarihi, yyyy-MM-dd formatında")] DateOnly appointmentDate,
            VeterinarianServices veterinarianServices,
            VeterinarianAvailabilityServices availabilityServices)
        {
            var veterinarians =
                await veterinarianServices.GetVeterinarianByClinicServiceAndDateAsync(
                    clinicId,
                    serviceId,
                    appointmentDate.DayOfWeek
                );


            List<string> results = new();

            foreach (var veterinarian in veterinarians)
            {

                var availableTimes = await availabilityServices.GetAvailableTimeSlotsAsync(
                    veterinarian.Id,
                    serviceId,
                    appointmentDate
                );

                if (!availableTimes.Any()) continue;

                results.Add($"{veterinarian.FullName}: {string.Join(", ", availableTimes)}");
            }    

            if (!results.Any())
                return "Seçilen tarih için uygun veteriner veya randevu saati bulunamadı.";

            return string.Join("\n", results);
        }
    }
}
