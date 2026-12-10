using Microsoft.AspNetCore.Mvc.Rendering;
using ClinicManagement.Models;
using ClinicManagement.DTOs;
using ClinicManagement.ViewModels.Species;

namespace ClinicManagement.Mappers
{
    public static class SpeciesMapper
    {
        public static SpeciesViewModel ToViewModel(
            Species species,
            int breedCount)
        {
            return new SpeciesViewModel
            {
                Id = species.Id,
                Name = species.Name,
                BreedCount = breedCount
            };
        }

        public static CreateSpeciesDto ToCreateDto(
            CreateSpeciesViewModel viewModel)
        {
            return new CreateSpeciesDto
            {
                Name = viewModel.Name.Trim()
            };
        }

        public static UpdateSpeciesDto ToUpdateDto(
            UpdateSpeciesViewModel viewModel)
        {
            return new UpdateSpeciesDto
            {
                Id = viewModel.Id,
                Name = viewModel.Name.Trim()
            };
        }

        public static SelectListItem ToSelectListItem(
            Species species)
        {
            return new SelectListItem
            {
                Value = species.Id.ToString(),
                Text = species.Name
            };
        }
    }
}