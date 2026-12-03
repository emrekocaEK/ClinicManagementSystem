using ClinicManagement.Context;
using ClinicManagement.DTOs;
using ClinicManagement.Models;
using ClinicManagement.Services;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Security.Claims;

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

        [McpServerTool(Name = "klinik_hizmetleri")]
        [Description("Kayıtlı klinikleri ve her kliniğin sunduğu aktif hizmetleri, veritabanı ID değerleriyle listeler.")]
        public static async Task<string> GetClinicServices(
            ClinicServices clinicServices,
            ClinicServiceServices clinicServiceServices)
        {
            var clinics = await clinicServices.GetAllClinicsAsync();

            List<string> results = new();

            foreach (var clinic in clinics)
            {
                var services =
                    await clinicServiceServices.GetActiveServicesByClinicIdAsync(
                        clinic.Id
                    );

                string serviceList = string.Join(
                    ", ",
                    services.Select(x => $"{x.Name} (Hizmet ID: {x.Id})")
                );

                results.Add(
                    $"Klinik: {clinic.Name} (Klinik ID: {clinic.Id})\n" +
                    $"Hizmetler: {serviceList}"
                );
            }

            return results.Count == 0
                ? "Kayıtlı klinik bulunamadı."
                : string.Join("\n\n", results);
        }

        // randevu oluşturma araçları

        private static async Task<string> CreateAppointmentRequest(
    string animalName,
    string clinicName,
    string serviceName,
    DateOnly appointmentDate,
    string? veterinarianName,
    ClaimsPrincipal? user,
    AppDbContext context,
    ClinicServices clinicServices,
    ClinicServiceServices clinicServiceServices,
    VeterinarianServices veterinarianServices,
    VeterinarianAvailabilityServices availabilityServices,
    AppointmentServices appointmentServices)
        {
            if (!int.TryParse(
                user?.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                out int ownerId))
                return "Kullanıcı kimliği doğrulanamadı.";

            var animal = await context.Animals.FirstOrDefaultAsync(x =>
                x.OwnerId == ownerId &&
                x.Name.ToLower() == animalName.Trim().ToLower());

            if (animal == null)
                return "Belirtilen isimde kayıtlı hayvan bulunamadı.";

            var clinics = await clinicServices.GetAllClinicsAsync();

            var clinic = clinics.FirstOrDefault(x =>
                x.Name.Equals(clinicName.Trim(), StringComparison.OrdinalIgnoreCase));

            if (clinic == null)
                return "Belirtilen klinik bulunamadı.";

            var services = await clinicServiceServices
                .GetActiveServicesByClinicIdAsync(clinic.Id);

            var service = services.FirstOrDefault(x =>
                x.Name.Equals(serviceName.Trim(), StringComparison.OrdinalIgnoreCase));

            if (service == null)
                return "Belirtilen hizmet bu klinikte bulunamadı.";

            var veterinarians =
                await veterinarianServices.GetVeterinarianByClinicServiceAndDateAsync(
                    clinic.Id, service.Id, appointmentDate.DayOfWeek);

            if (veterinarianName != null)
            {
                veterinarians = veterinarians.Where(x =>
                    x.FullName.Equals(
                        veterinarianName.Trim(),
                        StringComparison.OrdinalIgnoreCase)).ToList();
            }

            foreach (var veterinarian in veterinarians)
            {
                var availableTimes =
                    await availabilityServices.GetAvailableTimeSlotsAsync(
                        veterinarian.Id, service.Id, appointmentDate);

                if (!availableTimes.Any())
                    continue;

                TimeOnly selectedTime = TimeOnly.Parse(availableTimes.First());



                CreateAppointmentRequestDto dto = new()
                {
                    AnimalId = animal.Id,
                    ClinicId = clinic.Id,
                    VeterinarianId = veterinarian.Id,
                    ServiceId = service.Id,
                    StartAt = appointmentDate.ToDateTime(selectedTime)
                };

                bool result = await appointmentServices.CreateAppointmentRequestAsync(dto);

                if (result)
                {
                    return $"{appointmentDate:dd.MM.yyyy} tarihinde saat {selectedTime:HH:mm} için " +
                           $"{clinic.Name} kliniğinde, {veterinarian.FullName} veterinerine " +
                           $"{service.Name} randevu talebiniz oluşturuldu. Veteriner onayı bekleniyor.";
                }
            }

            return veterinarianName == null
                ? "Belirtilen tarihte uygun veteriner veya randevu saati bulunamadı."
                : "Belirtilen veteriner için uygun randevu saati bulunamadı.";
        }

        [McpServerTool(Name = "randevu_olustur")]
        [Description("Belirtilen hayvan, klinik, hizmet ve tarih için uygun bir veterinere ilk uygun saatte randevu talebi oluşturur.")]
        public static async Task<string> CreateAppointment(
            string animalName,
            string clinicName,
            string serviceName,
            DateOnly appointmentDate,
            ClaimsPrincipal? user,
            AppDbContext context,
            ClinicServices clinicServices,
            ClinicServiceServices clinicServiceServices,
            VeterinarianServices veterinarianServices,
            VeterinarianAvailabilityServices availabilityServices,
            AppointmentServices appointmentServices)
        {
            return await CreateAppointmentRequest(
                animalName, clinicName, serviceName, appointmentDate,
                null, user, context, clinicServices, clinicServiceServices,
                veterinarianServices, availabilityServices, appointmentServices);
        }


        [McpServerTool(Name = "veteriner_ile_randevu_olustur")]
        [Description("Belirtilen veteriner için uygun ilk saate randevu talebi oluşturur.")]
        public static async Task<string> CreateAppointmentWithVeterinarian(
            string animalName,
            string clinicName,
            string serviceName,
            string veterinarianName,
            DateOnly appointmentDate,
            ClaimsPrincipal? user,
            AppDbContext context,
            ClinicServices clinicServices,
            ClinicServiceServices clinicServiceServices,
            VeterinarianServices veterinarianServices,
            VeterinarianAvailabilityServices availabilityServices,
            AppointmentServices appointmentServices)
        {
            return await CreateAppointmentRequest(
                animalName, clinicName, serviceName, appointmentDate,
                veterinarianName, user, context, clinicServices, clinicServiceServices,
                veterinarianServices, availabilityServices, appointmentServices);
        }



    }
}