using ClinicManagement.DTOs;
using ClinicManagement.Mappers;
using ClinicManagement.Models;
using ClinicManagement.Services;
using ClinicManagement.ViewModels.Clinic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    public class ClinicController : Controller
    {
        ClinicServices _clinicServices;

        public ClinicController(ClinicServices clinicServices)
        {
            _clinicServices = clinicServices;
        }

        //// Bütün klinikleri listele  bu kısmı kaldırmaya karar verdim 
        //[HttpGet]
        //public async Task<IActionResult> Index()
        //{
        //    var clinics = await _clinicServices.GetAllClinicsAsync();

        //    List<ClinicViewModel> model = clinics
        //        .Select(x => ClinicMapper.ToViewModel(x))
        //        .ToList();

        //    return View(model);
        //}


        // Klinik oluşturma sayfası
        [HttpGet]
        public IActionResult Create()
        {
            CreateClinicViewModel model = new();

            return View(model);
        }


        // Klinik oluşturma işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateClinicViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            CreateClinicDto dto = ClinicMapper.ToCreateDto(model);

            bool result = await _clinicServices.CreateClinicAsync(dto);

            if (!result)
            {
                ModelState.AddModelError(
                    nameof(model.Name),
                    "Bu isimde bir klinik zaten mevcut.");

                return View(model);
            }

            TempData["SuccessMessage"] = "Klinik başarıyla oluşturuldu.";

            return RedirectToAction(nameof(Index));
        }


        // Klinik güncelleme sayfası
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            Clinic? clinic = await _clinicServices.GetClinicByIdAsync(id);

            if (clinic == null)
                return NotFound();

            UpdateClinicViewModel model =
                ClinicMapper.ToUpdateViewModel(clinic);

            return View(model);
        }


        // Klinik güncelleme işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UpdateClinicViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            UpdateClinicDto dto = ClinicMapper.ToUpdateDto(model);

            bool result = await _clinicServices.UpdateClinicAsync(dto);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Klinik güncellenemedi. Klinik bulunamamış veya aynı isimde başka bir klinik mevcut olabilir.");

                return View(model);
            }

            TempData["SuccessMessage"] = "Klinik başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }


        // Klinik silme işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            bool result = await _clinicServices.RemoveClinicAsync(id);

            if (!result)
            {
                TempData["ErrorMessage"] =
                    "Klinik silinemedi. Klinik bulunamamış veya kliniğe bağlı veteriner/randevu kayıtları mevcut olabilir.";
            }
            else
            {
                TempData["SuccessMessage"] = "Klinik başarıyla silindi.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Management()
        {
            var model = await PrepareManagementViewModelAsync();

            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateClinic(
            [Bind(Prefix = "CreateClinic")]
            CreateClinicViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                ViewData["OpenCreateModal"] = true;

                var model = await PrepareManagementViewModelAsync();
                model.CreateClinic = viewModel;

                return View("Management", model);
            }

            var dto = ClinicMapper.ToCreateDto(viewModel);

            bool result = await _clinicServices.CreateClinicAsync(dto);

            TempData[result ? "SuccessMessage" : "ErrorMessage"] =
                result
                    ? "Klinik başarıyla oluşturuldu."
                    : "Klinik oluşturulamadı. Aynı isimde bir klinik bulunuyor olabilir.";

            return RedirectToAction(nameof(Management));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateClinic(
            [Bind(Prefix = "UpdateClinic")]
            UpdateClinicViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                ViewData["OpenEditModal"] = true;

                var model = await PrepareManagementViewModelAsync();
                model.UpdateClinic = viewModel;

                return View("Management", model);
            }

            var dto = ClinicMapper.ToUpdateDto(viewModel);

            bool result = await _clinicServices.UpdateClinicAsync(dto);

            TempData[result ? "SuccessMessage" : "ErrorMessage"] =
                result
                    ? "Klinik bilgileri güncellendi."
                    : "Klinik güncellenemedi.";

            return RedirectToAction(nameof(Management));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveClinic(int clinicId)
        {
            bool result = await _clinicServices.RemoveClinicAsync(clinicId);

            TempData[result ? "SuccessMessage" : "ErrorMessage"] =
                result
                    ? "Klinik başarıyla silindi."
                    : "Kliniğin veteriner veya randevu kayıtları bulunduğu için silinemiyor.";

            return RedirectToAction(nameof(Management));
        }

        private async Task<ClinicManagementViewModel>
            PrepareManagementViewModelAsync()
        {
            var clinics = await _clinicServices.GetAllClinicsAsync();

            return new ClinicManagementViewModel
            {
                Clinics = clinics
                    .Select(ClinicMapper.ToViewModel)
                    .ToList()
            };
        }
    }
}
