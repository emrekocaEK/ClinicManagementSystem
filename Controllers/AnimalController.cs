using ClinicManagement.DTOs;
using ClinicManagement.Mappers;
using ClinicManagement.Models;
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

            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdValue, out int userId))return Challenge();

            CreateAnimalDto newAnimal = new CreateAnimalDto
            {
                OwnerId = userId,
                Name = model.Name,
                BreedId = model.BreedId,
                SpeciesId = model.SpeciesId,
                Birth = model.Birth,
                Weight = model.Weight
            };

            await _animalServices.CreateAnimalAsync(newAnimal);

            return RedirectToAction(nameof(Index));
        }

        public IActionResult AnimalAppointments()
        {
            // hayvanın randevuları ve aşı geçmişleri çekilip viewde gösterilecek hale getirilir.
            // hayvana randevu almak için bir alan tasarlanılır.
            return View();
        }

        private async Task PopulateAnimalDropdownsAsync(
            UpdateAnimalViewModel model)
        {
            var species = await _animalServices.GetAllSpeciesAsync();

            var breeds = await _animalServices.GetAllBreedsAsync();

            model.Species = AnimalMapper.ToSpeciesOptions(species);

            model.Breeds = AnimalMapper.ToBreedOptions(breeds);
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            // 1. Kullanıcı ID'sini cookie'den al.
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(userIdValue, out int userId))
                return Challenge();


            // 2. Hayvanı getir.
            Animal? animal = await _animalServices.GetAnimalById(id);

            // 3. Sahiplik kontrolü.
            if (animal == null || animal.OwnerId != userId)
                return NotFound();


            // 4. Entity -> ViewModel
            UpdateAnimalViewModel model = new UpdateAnimalViewModel
            {
                Id = animal.Id,
                Name = animal.Name,
                SpeciesId = animal.SpeciesId,
                BreedId = animal.BreedId,
                Birth = animal.Birth,
                Weight = animal.Weight
            };


            // 5. Dropdown seçeneklerini doldur.
            await PopulateAnimalDropdownsAsync(model);


            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UpdateAnimalViewModel model)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdValue, out int userId))
                return Challenge();

            Animal? animal = await _animalServices.GetAnimalById(model.Id);

            // Başkasının hayvanını güncellemesini engelle.
            if (animal == null || animal.OwnerId != userId)
                return NotFound();


            // 3. Dropdown listelerini yeniden doldur.
            await PopulateAnimalDropdownsAsync(model);


            // 4. ModelState kontrolü.
            if (!ModelState.IsValid)
                return View(model);


            // 5. Seçilen ırk, seçilen türe ait mi?
            bool breedsOfSpecies =
                await _animalServices.IsBreedbelongsToSpeciesAsync(
                    model.BreedId!.Value,
                    model.SpeciesId!.Value
                );

            if (!breedsOfSpecies)
            {
                ModelState.AddModelError(
                    nameof(model.BreedId),
                    "Seçilen ırk, seçilen hayvan türüne ait değil."
                );

                return View(model);
            }


            // 6. ViewModel -> DTO
            UpdateAnimalDto updateAnimal =
                AnimalMapper.ToUpdateDto(model);


            // 7. Güncelleme işlemi.
            bool result = await _animalServices.UpdateAnimalAsync(updateAnimal);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Hayvan güncellenirken bir hata oluştu."
                );

                return View(model);
            }


            TempData["SuccessMessage"] =
                "Hayvan bilgileriniz başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }

    }
}
