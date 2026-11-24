using ClinicManagement.Models;
using ClinicManagement.ViewModels.Animal;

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
    }
}
