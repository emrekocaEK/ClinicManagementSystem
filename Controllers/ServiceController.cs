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

    }
}
