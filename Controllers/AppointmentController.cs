using ClinicManagement.DTOs;
using ClinicManagement.Mapper;
using ClinicManagement.Mappers;
using ClinicManagement.Models;
using ClinicManagement.Services;
using ClinicManagement.ViewModels.Appointment;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ClinicManagement.Controllers
{
    public class AppointmentController : Controller
    {

        private readonly ServiceServices _serviceServices;
        private readonly ClinicServices _clinicServices;
        private readonly AnimalServices _animalServices;
        private readonly AppointmentServices _appointmentServices;
        private readonly VeterinarianServices _veterinarianServices;
        private readonly VaccinationRecordServices _vaccinationRecordServices;
        private readonly ClinicServiceServices _clinicServiceServices;

        public AppointmentController(
            AnimalServices animalServices,
            AppointmentServices appointmentServices,
            VeterinarianServices veterinarianServices,
            VaccinationRecordServices vaccinationRecordServices,
            ClinicServices clinicServices,
            ServiceServices serviceServices,
            ClinicServiceServices clinicServiceServices)
        {
            _animalServices = animalServices;
            _appointmentServices = appointmentServices;
            _veterinarianServices = veterinarianServices;
            _vaccinationRecordServices = vaccinationRecordServices;
            _clinicServices = clinicServices;
            _serviceServices = serviceServices;
            _clinicServiceServices = clinicServiceServices;
        }

        public async Task<IActionResult> Index()
        {
            string? userIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized();

            // Kullanıcının randevuları
            var appointments =
                await _appointmentServices.GetUserAppointmentsByIdAsync(userId);

            // Kullanıcının hayvanlarına ait aşı kayıtları
            var vaccinations =
                await _vaccinationRecordServices
                    .GetVaccinationRecordsByUserIdAsync(userId);

            // İki listeyi tek ViewModel içerisinde birleştir
            AppointmentIndexViewModel model = new()
            {
                Appointments = appointments
                    .Select(AppointmentMapper.ToViewModel)
                    .ToList(),

                VaccinationRecords = vaccinations
                    .Select(VaccinationRecordMapper.ToViewModel)
                    .ToList()
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> GetServicesByClinic(int clinicId)
        {
            if (clinicId <= 0)
                return BadRequest();

            var services = await _clinicServiceServices
                .GetActiveServicesByClinicIdAsync(clinicId);

            var result = services
                .Select(ServiceMapper.ToOption)
                .ToList();

            return Json(result);
        }


        [HttpGet]
        public async Task<IActionResult> GetVeterinariansByClinicAndService(
            int clinicId,
            int serviceId)
        {
            if (clinicId <= 0 || serviceId <= 0)
                return BadRequest();

            var veterinarians =
                await _veterinarianServices
                    .GetVeterinariansByClinicAndServiceAsync(
                        clinicId,
                        serviceId
                    );

            var result = veterinarians
                .Select(VeterinarianMapper.ToOption)
                .ToList();

            return Json(result);
        }


        // Kullanıcının giriş yapan hesabının Id bilgisini alır.
        private int? GetCurrentUserId()
        {
            string? userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (int.TryParse(userId, out int id))
                return id;

            return null;
        }


        // Sayfa ilk açıldığında çalışır.
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            int? userId = GetCurrentUserId();

            if (userId == null)
                return Forbid();

            CreateAppointmentViewModel model =
                new CreateAppointmentViewModel();

            await PopulateCreateViewModel(model, userId.Value);

            return View(model);
        }

        // Randevu talebini oluşturur.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateAppointmentViewModel model)
        {
            int? userId = GetCurrentUserId();

            if (userId == null)
                return Forbid();

            // Hayvan gerçekten bu kullanıcıya mı ait?
            if (model.AnimalId.HasValue)
            {
                Animal? selectedAnimal =
                    await _animalServices.GetAnimalById(
                        model.AnimalId.Value);

                if (selectedAnimal == null ||
                    selectedAnimal.OwnerId != userId.Value)
                {
                    return Forbid();
                }
            }

            if (!ModelState.IsValid)
            {
                model.CurrentStep = 2;

                await PopulateCreateViewModel(model, userId.Value);

                return View(model);
            }

            CreateAppointmentRequestDto appointmentDto =
                AppointmentMapper.ToRequestDto(model);

            bool result =
                await _appointmentServices
                    .CreateAppointmentRequestAsync(appointmentDto);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Randevu oluşturulamadı. Seçtiğiniz saat dolmuş veya seçimleriniz geçersiz olabilir.");

                model.CurrentStep = 3;

                await PopulateCreateViewModel(model, userId.Value);

                return View(model);
            }

            TempData["SuccessMessage"] =
                "Randevu talebiniz başarıyla oluşturuldu.";

            return RedirectToAction(nameof(Create));
        }


        // ViewModel içerisinde gösterilecek verileri hazırlar.
        private async Task PopulateCreateViewModel(
             CreateAppointmentViewModel model,
             int userId)
        {
            model.Services = new(); 
            model.Veterinarians = new();
            model.Services = new();

            var animals =
                await _animalServices.GetUserAnimalsByIdAsync(userId);

            model.Animals = animals
                .Select(AnimalMapper.ToOption)
                .ToList();


            var clinics =
                await _clinicServices.GetAllClinicsAsync();

            model.Clinics = clinics
                .Select(ClinicMapper.ToOption)
                .ToList();

            if (model.ClinicId.HasValue)
            {
                var services =
                    await _clinicServiceServices
                        .GetActiveServicesByClinicIdAsync(
                            model.ClinicId.Value
                        );

                model.Services = services
                    .Select(ServiceMapper.ToOption)
                    .ToList();
            }

            if (model.ClinicId.HasValue && model.ServiceId.HasValue)
            {
                var veterinarians =
                    await _veterinarianServices
                        .GetVeterinariansByClinicAndServiceAsync(
                            model.ClinicId.Value,
                            model.ServiceId.Value
                        );

                model.Veterinarians = veterinarians
                    .Select(VeterinarianMapper.ToOption)
                    .ToList();
            }
        }
    }
}
