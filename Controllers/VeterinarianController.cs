using ClinicManagement.Mappers;
using ClinicManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    public class VeterinarianController : Controller
    {
        private readonly VeterinarianServices _veterinarianServices;

        public VeterinarianController(VeterinarianServices veterinarianServices)
        {
            _veterinarianServices = veterinarianServices;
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

    }
}
