
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClinicManagement.Services;
using ClinicManagement.Mappers;
using ClinicManagement.ViewModels.Breed;

namespace ClinicManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BreedController : Controller
    {
        private readonly BreedServices _breedServices;
        private readonly SpeciesServices _speciesServices;

        public BreedController(
            BreedServices breedServices,
            SpeciesServices speciesServices)
        {
            _breedServices = breedServices;
            _speciesServices = speciesServices;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int speciesId)
        {
            var species = await _speciesServices.GetSpeciesByIdAsync(speciesId);

            if (species == null)
                return NotFound();

            var model = await PrepareManagementViewModelAsync(speciesId);

            return View(model);
        }

        // Yeni ırk oluştur
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBreed(
            [Bind(Prefix = "CreateBreed")]
            CreateBreedViewModel viewModel)
        {
            var species = await _speciesServices.GetSpeciesByIdAsync(
                viewModel.SpeciesId);

            if (species == null)
                return NotFound();

            if (!ModelState.IsValid)
            {
                ViewData["OpenCreateModal"] = true;

                var model = await PrepareManagementViewModelAsync(
                    viewModel.SpeciesId,
                    createBreed: viewModel);

                return View("Index", model);
            }

            var dto = BreedMapper.ToCreateDto(viewModel);

            bool result = await _breedServices.CreateBreedAsync(dto);

            TempData[result ? "SuccessMessage" : "ErrorMessage"] =
                result
                    ? "Irk başarıyla oluşturuldu."
                    : "Irk oluşturulamadı. Aynı türde bu isimde bir ırk zaten bulunuyor olabilir.";

            return RedirectToAction(
                nameof(Index),
                new { speciesId = viewModel.SpeciesId });
        }

        // Irk bilgilerini güncelle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateBreed(
            [Bind(Prefix = "UpdateBreed")]
            UpdateBreedViewModel viewModel)
        {
            var species = await _speciesServices.GetSpeciesByIdAsync(
                viewModel.SpeciesId);

            if (species == null)
                return NotFound();

            var existingBreed = await _breedServices.GetBreedByIdAsync(
                viewModel.Id);

            // Başka bir türe ait ırkın değiştirilmesini engelle.
            if (existingBreed == null ||
                existingBreed.SpeciesId != viewModel.SpeciesId)
                return NotFound();

            if (!ModelState.IsValid)
            {
                ViewData["OpenEditModal"] = true;

                var model = await PrepareManagementViewModelAsync(
                    viewModel.SpeciesId,
                    updateBreed: viewModel);

                return View("Index", model);
            }

            var dto = BreedMapper.ToUpdateDto(viewModel);

            bool result = await _breedServices.UpdateBreedAsync(dto);

            TempData[result ? "SuccessMessage" : "ErrorMessage"] =
                result
                    ? "Irk bilgileri başarıyla güncellendi."
                    : "Irk güncellenemedi. Aynı türde bu isimde bir ırk bulunuyor olabilir.";

            return RedirectToAction(
                nameof(Index),
                new { speciesId = viewModel.SpeciesId });
        }

        // Irkı sil
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveBreed(
            int breedId,
            int speciesId)
        {
            var breed = await _breedServices.GetBreedByIdAsync(breedId);

            if (breed == null || breed.SpeciesId != speciesId)
                return NotFound();

            bool result = await _breedServices.RemoveBreedAsync(breedId);

            TempData[result ? "SuccessMessage" : "ErrorMessage"] =
                result
                    ? "Irk başarıyla silindi."
                    : "Bu ırk bir hayvan tarafından kullanıldığı için silinemiyor.";

            return RedirectToAction(
                nameof(Index),
                new { speciesId });
        }

        private async Task<BreedManagementViewModel>
            PrepareManagementViewModelAsync(
                int speciesId,
                CreateBreedViewModel? createBreed = null,
                UpdateBreedViewModel? updateBreed = null)
        {
            var species = await _speciesServices.GetSpeciesByIdAsync(speciesId);

            var breeds = await _breedServices
                .GetBreedsBySpeciesIdAsync(speciesId);

            return new BreedManagementViewModel
            {
                SpeciesId = speciesId,
                SpeciesName = species!.Name,

                CreateBreed = createBreed ?? new CreateBreedViewModel
                {
                    SpeciesId = speciesId
                },

                UpdateBreed = updateBreed ?? new UpdateBreedViewModel
                {
                    SpeciesId = speciesId
                },

                Breeds = breeds
                    .Select(BreedMapper.ToViewModel)
                    .ToList()
            };
        }
    }
}
