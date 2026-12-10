using ClinicManagement.Models;
using ClinicManagement.DTOs;
using ClinicManagement.ViewModels.Breed;

namespace ClinicManagement.Mappers
{
    public static class BreedMapper
    {
        public static BreedViewModel ToViewModel(Breed breed)
        {
            return new BreedViewModel
            {
                Id = breed.Id,
                Name = breed.Name,
                SpeciesId = breed.SpeciesId,
                SpeciesName = breed.Species?.Name ?? string.Empty
            };
        }

        public static CreateBreedDto ToCreateDto(
            CreateBreedViewModel viewModel)
        {
            return new CreateBreedDto
            {
                Name = viewModel.Name.Trim(),
                SpeciesId = viewModel.SpeciesId
            };
        }

        public static UpdateBreedDto ToUpdateDto(
            UpdateBreedViewModel viewModel)
        {
            return new UpdateBreedDto
            {
                Id = viewModel.Id,
                Name = viewModel.Name.Trim(),
                SpeciesId = viewModel.SpeciesId
            };
        }

        // Mevcut BreedOptionViewModel için dönüşüm.
        public static BreedOptionViewModel ToOption(Breed breed)
        {
            return new BreedOptionViewModel
            {
                Id = breed.Id,
                Name = breed.Name,
                SpeciesId = breed.SpeciesId
            };
        }
    }
}