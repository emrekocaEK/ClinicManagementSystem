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
        public IActionResult Index()
        {
            return View();
        }

        private readonly AnimalServices _animalServices;
        private readonly AppointmentServices _appointmentServices;
        private readonly VeterinarianServices _veterinarianServices;

        public AppointmentController(
            AnimalServices animalServices,
            AppointmentServices appointmentServices,
            VeterinarianServices veterinarianServices)
        {
            _animalServices = animalServices;
            _appointmentServices = appointmentServices;
            _veterinarianServices = veterinarianServices;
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


        // Hizmet seçildikten sonra uygun veterinerleri getirir.
        [HttpGet]
        public async Task<IActionResult> GetVeterinariansByService(
            int serviceId)
        {
            if (serviceId <= 0)
                return BadRequest();

            var veterinarians =
                await _veterinarianServices
                    .GetVeterinariansByServiceAsync(serviceId);

            var result = veterinarians
                .Select(VeterinarianMapper.ToOption)
                .ToList();

            return Json(result);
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

                model.CurrentStep = 2;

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
            // Kullanıcının kendi hayvanları
            var animals =
                await _animalServices.GetUserAnimalsByIdAsync(userId);

            model.Animals = animals
                .Select(AnimalMapper.ToOption)
                .ToList();


            // Aktif hizmetler
            var services =
                await _appointmentServices.GetActiveServicesAsync();

            model.Services = services
                .Select(ServiceMapper.ToOption)
                .ToList();


            // Modelde önceden bir hizmet seçilmişse
            // o hizmeti veren veterinerleri de yükle.
            if (model.ServiceId.HasValue)
            {
                var veterinarians =
                    await _veterinarianServices
                        .GetVeterinariansByServiceAsync(
                            model.ServiceId.Value);

                model.Veterinarians = veterinarians
                    .Select(VeterinarianMapper.ToOption)
                    .ToList();
            }
        }
    }
}
