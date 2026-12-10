using ClinicManagement.DTOs;
using ClinicManagement.Models;
using ClinicManagement.Services;
using ClinicManagement.ViewModels.Animal;
using ClinicManagement.ViewModels.Breed;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicManagement.Mappers
{
    public static class AnimalMapper
    {
        public static AnimalOptionViewModel ToOption(Animal animal)
        {
            return new AnimalOptionViewModel
            {
                Id = animal.Id,
                Name = animal.Name
            };
        }

        public static AnimalViewModel ToViewModel(Animal animal)
        {
            return new AnimalViewModel
            {
                Id = animal.Id,
                Name = animal.Name,
                BreedName = animal.Breed.Name,
                SpeciesName = animal.Species.Name,
                Birth = animal.Birth,
                Weight = animal.Weight
            };
        }

        // Species -> SelectListItem
        public static List<SelectListItem> ToSpeciesOptions(
            List<Species> species)
        {
            return species.Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name
            }).ToList();
        }

        public static List<BreedOptionViewModel> ToBreedOptions(
            IEnumerable<Breed> breeds)
        {
            return breeds.Select(x => new BreedOptionViewModel
            {
                Id = x.Id,
                Name = x.Name,
                SpeciesId = x.SpeciesId
            }).ToList();
        }

        public static UpdateAnimalViewModel ToUpdateViewModel(
           Animal animal,
           IEnumerable<Species> species,
           IEnumerable<Breed> breeds)
        {
            return new UpdateAnimalViewModel
            {
                Id = animal.Id,
                Name = animal.Name,
                SpeciesId = animal.SpeciesId,
                BreedId = animal.BreedId,
                Birth = animal.Birth,
                Weight = animal.Weight,

                Species = ToSpeciesOptions(species),
                Breeds = ToBreedOptions(breeds)
            };
        }

        public static UpdateAnimalDto ToUpdateDto(
            UpdateAnimalViewModel model)
        {
            return new UpdateAnimalDto
            {
                Id = model.Id,
                Name = model.Name,
                SpeciesId = model.SpeciesId!.Value,
                BreedId = model.BreedId!.Value,
                Birth = model.Birth!.Value,
                Weight = model.Weight!.Value
            };
        }

        public static List<SelectListItem> ToSpeciesOptions(
            IEnumerable<Species> species)
        {
            return species.Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name
            }).ToList();
        }

    }
}
