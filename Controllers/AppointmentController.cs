using ClinicManagement.DTOs;
using ClinicManagement.Enums;
using ClinicManagement.Mapper;
using ClinicManagement.Mappers;
using ClinicManagement.Models;
using ClinicManagement.Services;
using ClinicManagement.ViewModels.Appointment;
using ClinicManagement.ViewModels.Vaccine;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Security.Claims;

namespace ClinicManagement.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly VeterinarianAvailabilityServices _veterinarianAvailabilityServices;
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
            ClinicServiceServices clinicServiceServices,
            VeterinarianAvailabilityServices veterinarianAvailabilityServices)
        {
            _animalServices = animalServices;
            _appointmentServices = appointmentServices;
            _veterinarianServices = veterinarianServices;
            _vaccinationRecordServices = vaccinationRecordServices;
            _clinicServices = clinicServices;
            _clinicServiceServices = clinicServiceServices;
            _veterinarianAvailabilityServices = veterinarianAvailabilityServices;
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

        private async Task<Veterinarian?> GetCurrentVeterinarianAsync()
        {
            string? userIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int userId))
                return null;

            return await _veterinarianServices
                .GetVeterinarianByUserIdAsync(userId);
        }

        [HttpGet]
        public async Task<IActionResult> Management()
        {
            var veterinarian = await GetCurrentVeterinarianAsync();

            if (veterinarian == null)
                return Forbid();

            var appointments =
                await _appointmentServices.GetAppointmentsByVeterinarianIdAsync(
                    veterinarian.Id);

            AppointmentManagementViewModel model = new()
            {
                ConfirmedAppointments = appointments
                    .Where(x => x.State == AppointmentStateEnum.Confirmed)
                    .Select(AppointmentMapper.ToVeterinarianManagementOption)
                    .ToList(),

                PendingAppointments = appointments
                    .Where(x => x.State == AppointmentStateEnum.Pending)
                    .Select(AppointmentMapper.ToVeterinarianManagementOption)
                    .ToList(),

                HistoryAppointments = appointments
                    .Where(x =>
                        x.State == AppointmentStateEnum.Rejected ||
                        x.State == AppointmentStateEnum.Cancelled ||
                        x.State == AppointmentStateEnum.Completed ||
                        x.State == AppointmentStateEnum.NoShow)
                    .OrderByDescending(x => x.StartAt)
                    .Select(AppointmentMapper.ToVeterinarianManagementOption)
                    .ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm(int id)
        {
            var veterinarian = await GetCurrentVeterinarianAsync();

            if (veterinarian == null)
                return Forbid();

            bool result = await _appointmentServices
                .ApproveAppointmentAsync(id, veterinarian.Id);

            TempData[result ? "SuccessMessage" : "ErrorMessage"] =
                result ? "Randevu onaylandı." : "Randevu onaylanamadı.";

            return RedirectToAction("Management");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(RejectAppointmentViewModel model)
        {
            var veterinarian = await GetCurrentVeterinarianAsync();

            if (veterinarian == null)
                return Forbid();

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Reddetme bilgileri geçersiz.";
                return RedirectToAction("Management");
            }

            RejectAppointmentDto dto = new()
            {
                Id = model.Id,
                RejectReason = model.RejectReason
            };

            bool result = await _appointmentServices
                .RejectAppointmentRequestAsync(dto, veterinarian.Id);

            TempData[result ? "SuccessMessage" : "ErrorMessage"] =
                result ? "Randevu reddedildi." : "Randevu reddedilemedi.";

            return RedirectToAction("Management");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Complete(ExaminationAppointmentViewModel model)
        {
            var veterinarian = await GetCurrentVeterinarianAsync();

            if (veterinarian == null)
                return Forbid();

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Muayene bilgileri geçersiz.";
                return RedirectToAction("Management");
            }

            ExaminationAppointmentDto dto = new()
            {
                Id = model.Id,
                ExaminationNote = model.ExaminationNote
            };

            bool result = await _appointmentServices
                .ExaminationAppointmentRequestAsync(dto, veterinarian.Id);

            TempData[result ? "SuccessMessage" : "ErrorMessage"] =
                result ? "Muayene tamamlandı." : "Muayene tamamlanamadı.";

            return RedirectToAction("Management");
        }

        // aşı kaydı oluşturma 

        [HttpPost]
        [Authorize(Roles = "Veterinarian")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateVaccinationRecord(
            CreateVaccinationRecordViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Aşı bilgilerini kontrol ediniz.";
                return RedirectToAction("Management");
            }

            var veterinarian = await GetCurrentVeterinarianAsync();

            if (veterinarian == null)
                return Forbid();

            CreateVaccinationRecordDto dto =
                VaccinationRecordMapper.ToCreateDto(viewModel);

            bool result = await _vaccinationRecordServices
                .CreateVaccinationRecordAsync(dto);

            TempData[result ? "SuccessMessage" : "ErrorMessage"] =
                result
                    ? "Aşı kaydı başarıyla oluşturuldu."
                    : "Aşı kaydı oluşturulamadı.";

            return RedirectToAction("Management");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            string? userIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized();

            bool result = await _appointmentServices
                .CancelAppointmentAsync(id, userId);

            if (result)
                TempData["SuccessMessage"] = "Randevunuz başarıyla iptal edildi.";
            else
                TempData["ErrorMessage"] = "Randevu iptal edilemedi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
    public async Task<IActionResult> GetAvailableTimeSlots(
    int veterinarianId,
    int serviceId,
    string appointmentDate)
    {
        if (veterinarianId <= 0 || serviceId <= 0 ||
            !DateOnly.TryParseExact(
                appointmentDate,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateOnly date))
        {
            return BadRequest(new
            {
                success = false,
                message = "Geçersiz randevu bilgileri."
            });
        }

        var slots = await _veterinarianAvailabilityServices
            .GetAvailableTimeSlotsAsync(veterinarianId, serviceId, date);

        return Json(new
        {
            success = true,
            slots
        });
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
