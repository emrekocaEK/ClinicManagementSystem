using ClinicManagement.Context;
using ClinicManagement.Mappers;
using ClinicManagement.Services;
using ClinicManagement.ViewModels.Service;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    public class ServiceController : Controller
    {
        private readonly ServiceServices _serviceServices;

        public ServiceController(ServiceServices serviceServices)
        {
            _serviceServices = serviceServices;
        }

        public async Task<IActionResult> Index()
        {
            var services = await _serviceServices.GetActiveServicesAsync();

            List<ServiceViewModel> model = services
                .Select(ServiceMapper.ToViewModel)
                .ToList();

            return View(model);
        }

        // Hizmet yönetim sayfası
        [HttpGet]
        public async Task<IActionResult> Management()
        {
            var model = await PrepareManagementViewModelAsync();

            return View(model);
        }

        // Yeni hizmet oluştur
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateService(
            CreateServiceViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                ViewData["OpenCreateModal"] = true;

                var model = await PrepareManagementViewModelAsync(
                    createService: viewModel);

                return View("Index", model);
            }

            var dto = ServiceMapper.ToCreateDto(viewModel);

            bool result = await _serviceServices.CreateServiceAsync(dto);

            TempData[result ? "SuccessMessage" : "ErrorMessage"] =
                result
                    ? "Hizmet başarıyla oluşturuldu."
                    : "Hizmet oluşturulamadı. Aynı isimde bir hizmet bulunuyor olabilir.";

            return RedirectToAction(nameof(Index));
        }

        // Hizmet bilgilerini güncelle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateService(
            UpdateServiceViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                ViewData["OpenEditModal"] = true;

                var model = await PrepareManagementViewModelAsync(
                    updateService: viewModel);

                return View("Index", model);
            }

            var dto = ServiceMapper.ToUpdateDto(viewModel);

            bool result = await _serviceServices.UpdateServiceAsync(dto);

            TempData[result ? "SuccessMessage" : "ErrorMessage"] =
                result
                    ? "Hizmet bilgileri güncellendi."
                    : "Hizmet güncellenemedi.";

            return RedirectToAction(nameof(Index));
        }

        // Hizmeti sil veya pasife al
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveService(int serviceId)
        {
            bool result = await _serviceServices.RemoveServiceAsync(serviceId);

            TempData[result ? "SuccessMessage" : "ErrorMessage"] =
                result
                    ? "Hizmet kaldırıldı veya pasif duruma getirildi."
                    : "Hizmet bulunamadı veya işlem gerçekleştirilemedi.";

            return RedirectToAction(nameof(Index));
        }

        // Yönetim sayfası ViewModel'ini hazırla
        private async Task<ServiceManagementViewModel>
            PrepareManagementViewModelAsync(
                CreateServiceViewModel? createService = null,
                UpdateServiceViewModel? updateService = null)
        {
            var services = await _serviceServices.GetAllServicesAsync();

            return new ServiceManagementViewModel
            {
                CreateService = createService ?? new(),
                UpdateService = updateService ?? new(),

                Services = services
                    .Select(ServiceMapper.ToViewModel)
                    .ToList()
            };
        }

    }
}
