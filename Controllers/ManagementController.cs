using ClinicManagement.Services;
using ClinicManagement.ViewModels.Management;
using ClinicManagement.ViewModels.Service;
using ClinicManagement.ViewModels.Veterinarian;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    public class ManagementController : Controller
    {
        private readonly ServiceServices _serviceServices;
        private readonly VeterinarianServices _veterinarianServices;
        private readonly AppointmentServices _appointmentServices;

        public ManagementController(
            ServiceServices serviceServices,
            VeterinarianServices veterinarianServices,
            AppointmentServices appointmentServices)
        {
            _serviceServices = serviceServices;
            _veterinarianServices = veterinarianServices;
            _appointmentServices = appointmentServices;
        }

        public async Task<IActionResult> Index()
        {
            var services = await _serviceServices.GetAllServicesAsync();

            var veterinarians =
                await _veterinarianServices.GetAllVeterinariansAsync();

            RevenueManagementViewModel model = new();

            // Hizmetlerin cirolarını hazırla.
            foreach (var service in services)
            {
                float revenue = await _appointmentServices
                    .GetAppointmentSumByServiceId(service.Id);

                model.Services.Add(new ServiceRevenueViewModel
                {
                    Id = service.Id,
                    Name = service.Name,
                    Description = service.Description,
                    Duration = service.Duration,
                    Price = service.Price,
                    TotalRevenue = revenue
                });
            }

            // Veterinerlerin cirolarını hazırla.

            foreach (var veterinarian in veterinarians)
            {
                float revenue = await _appointmentServices
                    .GetAppointmentSumByVeterinarianId(veterinarian.Id);

                model.Veterinarians.Add(new VeterinarianRevenueViewModel
                {
                    Id = veterinarian.Id,
                    FullName = veterinarian.FullName,
                    ProfessionName = veterinarian.ProfessionName,
                    ClinicName = veterinarian.Clinic.Name,
                    ClinicLocation = veterinarian.Clinic.Location,
                    ClinicTelephone = veterinarian.Clinic.Telephone,
                    TotalRevenue = revenue
                });
            }

            return View(model);
        }
    }
}
