
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClinicManagement.Services;
using ClinicManagement.Mappers;
using ClinicManagement.ViewModels.Species;

namespace ClinicManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SpeciesController : Controller
    {
        private readonly SpeciesServices _speciesServices;
        private readonly BreedServices _breedServices;

        public SpeciesController(
            SpeciesServices speciesServices,
            BreedServices breedServices)
        {
            _speciesServices = speciesServices;
            _breedServices = breedServices;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = await PrepareManagementViewModelAsync();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSpecies(
            [Bind(Prefix = "CreateSpecies")]
            CreateSpeciesViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                ViewData["OpenCreateModal"] = true;

                var model = await PrepareManagementViewModelAsync();
                model.CreateSpecies = viewModel;

                return View("Index", model);
            }

            var dto = SpeciesMapper.ToCreateDto(viewModel);

            bool result = await _speciesServices.CreateSpeciesAsync(dto);

            TempData[result ? "SuccessMessage" : "ErrorMessage"] =
                result
                    ? "Hayvan türü başarıyla oluşturuldu."
                    : "Bu isimde bir tür zaten mevcut veya kayıt oluşturulamadı.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateSpecies(
            [Bind(Prefix = "UpdateSpecies")]
            UpdateSpeciesViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                ViewData["OpenEditModal"] = true;

                var model = await PrepareManagementViewModelAsync();
                model.UpdateSpecies = viewModel;

                return View("Index", model);
            }

            var dto = SpeciesMapper.ToUpdateDto(viewModel);

            bool result = await _speciesServices.UpdateSpeciesAsync(dto);

            TempData[result ? "SuccessMessage" : "ErrorMessage"] =
                result
                    ? "Tür bilgileri başarıyla güncellendi."
                    : "Tür güncellenemedi. Aynı isimde başka bir tür bulunuyor olabilir.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveSpecies(int speciesId)
        {
            bool result =
                await _speciesServices.RemoveSpeciesAsync(speciesId);

            TempData[result ? "SuccessMessage" : "ErrorMessage"] =
                result
                    ? "Tür ve ilişkili kullanılmayan ırkları silindi."
                    : "Tür silinemedi. Bu tür bir hayvan tarafından kullanılıyor olabilir.";

            return RedirectToAction(nameof(Index));
        }

        private async Task<SpeciesManagementViewModel>
            PrepareManagementViewModelAsync()
        {
            var speciesList = await _speciesServices.GetAllSpeciesAsync();
            var breedList = await _breedServices.GetAllBreedsAsync();

            var breedCounts = breedList
                .GroupBy(x => x.SpeciesId)
                .ToDictionary(x => x.Key, x => x.Count());

            return new SpeciesManagementViewModel
            {
                Species = speciesList.Select(species =>
                    SpeciesMapper.ToViewModel(
                        species,
                        breedCounts.TryGetValue(
                            species.Id, out int count) ? count : 0
                    )
                ).ToList()
            };
        }
    }
}
