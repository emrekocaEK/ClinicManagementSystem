using ClinicManagement.Mappers;
using ClinicManagement.Services;
using ClinicManagement.ViewModels.Animal;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ClinicManagement.Controllers
{
    public class AnimalController : Controller
    {
        private readonly AnimalServices _animalServices;

        public AnimalController(AnimalServices animalServices)
        {
            _animalServices = animalServices;
        }

        public async Task<IActionResult> Index()
        {
            // Giriş yapan kullanıcının ID'sini Cookie Claim üzerinden al.
            string? userIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized();

            // Kullanıcının hayvanlarını getir.
            var animals =
                await _animalServices.GetUserAnimalsByIdAsync(userId);

            // Entity listesini ViewModel listesine dönüştür.
            List<AnimalViewModel> model = animals
                .Select(AnimalMapper.ToViewModel)
                .ToList();

            return View(model);
        }

        public async Task<IActionResult> Create()
        {
            CreateAnimalViewModel model = new CreateAnimalViewModel();

            var species = await _animalServices.GetAllSpeciesAsync();
            var breeds = await _animalServices.GetAllBreedsAsync();

            model.Species = AnimalMapper.ToSpeciesOptions(species);
            model.Breeds = AnimalMapper.ToBreedOptions(breeds);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateAnimalViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Kayıt işlemleri...

            return RedirectToAction(nameof(Index));
        }

        public IActionResult AnimalAppointments()
        {
            // hayvanın randevuları ve aşı geçmişleri çekilip viewde gösterilecek hale getirilir.
            // hayvana randevu almak için bir alan tasarlanılır.
            return View();
        }

    }
}
