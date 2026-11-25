using ClinicManagement.Models;
using ClinicManagement.ViewModels.Animal;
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

        // Breed -> SelectListItem
        public static List<SelectListItem> ToBreedOptions(
            List<Breed> breeds)
        {
            return breeds.Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name
            }).ToList();
        }


    }
}
