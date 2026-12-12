using ClinicManagement.DTOs;
using ClinicManagement.Mappers;
using ClinicManagement.Models;
using ClinicManagement.Services;
using ClinicManagement.ViewModels.Veterinarian;
using ClinicManagement.ViewModels.VeterinarianAvailability;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicManagement.Controllers
{
    public class VeterinarianController : Controller
    {
        private readonly VeterinarianServices _veterinarianServices;
        private readonly VeterinarianAvailabilityServices _availabilityServices;
        private readonly ClinicServices _clinicServices;
        private readonly ProfessionServices _professionServices;

        public VeterinarianController(
            VeterinarianServices veterinarianServices,
            ClinicServices clinicServices,
            ProfessionServices professionServices,
            VeterinarianAvailabilityServices availabilityServices)
        {
            _veterinarianServices = veterinarianServices;
            _clinicServices = clinicServices;
            _professionServices = professionServices;
            _availabilityServices = availabilityServices;
        }

        public async Task<IActionResult> Index()
        {
            // Bütün aktif veterinerleri getir.
            var veterinarians =
                await _veterinarianServices.GetAllVeterinariansAsync();

            // Entity -> ViewModel
            ClinicManagement.ViewModels.Veterinarian.VeterinarianIndexViewModel model = new()
            {
                Veterinarians = veterinarians
                    .Select(VeterinarianMapper.ToOption)
                    .ToList()
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Management()
        {
            var veterinarians =
                await _veterinarianServices.GetAllVeterinariansAsync();

            var model = VeterinarianMapper.ToListViewModel(veterinarians);

            return View(model);
        }

        // Veteriner yönetim ekranı
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            CreateVeterinarianViewModel model = new();

            await LoadCreateOptionsAsync(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateVeterinarianViewModel model)
        {
            ValidateAvailabilityRows(model.Availabilities);

            if (!ModelState.IsValid)
            {
                await LoadCreateOptionsAsync(model);
                return View(model);
            }

            CreateVeterinarianDto dto =
                VeterinarianMapper.ToCreateDto(model);

            bool result =
                await _veterinarianServices.CreateVeterinarianAsync(dto);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Veteriner oluşturulamadı. Kullanıcı e-postasını, uzmanlık ve klinik bilgilerini kontrol edin.");

                await LoadCreateOptionsAsync(model);
                return View(model);
            }

            TempData["Success"] = "Veteriner başarıyla oluşturuldu.";

            return RedirectToAction(nameof(Management));
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            Veterinarian? veterinarian =
                await _veterinarianServices.GetVeterinarianDetailsByIdAsync(id);

            if (veterinarian == null)
                return NotFound();

            var availabilities =
                await _availabilityServices.GetVeterinarianAvailabilitiesAsync(id);

            UpdateVeterinarianViewModel model = new()
            {
                Id = veterinarian.Id,

                Name = veterinarian.User.Name,
                Surname = veterinarian.User.Surname,
                Email = veterinarian.User.Email,
                PhoneNumber = veterinarian.User.PhoneNumber,

                ProfessionId = veterinarian.ProfessionId,
                LicenseNumber = veterinarian.LicenseNumber,
                ClinicId = veterinarian.ClinicId,

                Availabilities = availabilities.Select(x =>
                    new VeterinarianAvailabilityViewModel
                    {
                        Id = x.Id,
                        DayOfWeek = x.DayOfWeek,
                        StartTime = x.StartTime,
                        EndTime = x.EndTime
                    }).ToList()
            };

            await LoadUpdateOptionsAsync(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(
            UpdateVeterinarianViewModel model)
        {
            ValidateAvailabilityRows(model.Availabilities);

            if (!ModelState.IsValid)
            {
                await LoadUpdateOptionsAsync(model);
                return View(model);
            }

            UpdateVeterinarianDto dto =
                VeterinarianMapper.ToUpdateDto(model);

            bool result =
                await _veterinarianServices.UpdateVeterinarianAsync(dto);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Güncelleme yapılamadı. E-posta adresini, bilgileri ve mevcut randevuları kontrol edin.");

                await LoadUpdateOptionsAsync(model);
                return View(model);
            }

            TempData["Success"] = "Veteriner bilgileri başarıyla güncellendi.";

            return RedirectToAction(nameof(Management));
        }

        private async Task LoadCreateOptionsAsync(
    CreateVeterinarianViewModel model)
        {
            var clinics = await _clinicServices.GetAllClinicsAsync();

            var professions =
                await _professionServices.GetAllProfessionsAsync();

            model.Clinics = clinics.Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name
            }).ToList();

            model.Professions = professions.Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name
            }).ToList();
        }

        private async Task LoadUpdateOptionsAsync(
            UpdateVeterinarianViewModel model)
        {
            var clinics = await _clinicServices.GetAllClinicsAsync();

            var professions =
                await _professionServices.GetAllProfessionsAsync();

            model.Clinics = clinics.Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name
            }).ToList();

            model.Professions = professions.Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name
            }).ToList();
        }

        private void ValidateAvailabilityRows(
    List<VeterinarianAvailabilityViewModel> availabilities)
        {
            if (availabilities == null || !availabilities.Any())
            {
                ModelState.AddModelError(
                    nameof(availabilities),
                    "En az bir çalışma aralığı eklemelisiniz.");

                return;
            }

            foreach (var item in availabilities)
            {
                if (!Enum.IsDefined(typeof(DayOfWeek), item.DayOfWeek))
                {
                    ModelState.AddModelError(
                        nameof(availabilities),
                        "Geçersiz çalışma günü.");

                    return;
                }

                if (item.StartTime >= item.EndTime)
                {
                    ModelState.AddModelError(
                        nameof(availabilities),
                        "Başlangıç saati bitiş saatinden önce olmalıdır.");
                }
            }

            foreach (var group in availabilities.GroupBy(x => x.DayOfWeek))
            {
                var ordered = group
                    .OrderBy(x => x.StartTime)
                    .ToList();

                for (int i = 1; i < ordered.Count; i++)
                {
                    if (ordered[i].StartTime < ordered[i - 1].EndTime)
                    {
                        ModelState.AddModelError(
                            nameof(availabilities),
                            $"{group.Key} günü için çalışma saatleri çakışıyor.");

                        break;
                    }
                }
            }
        }
    }
}
