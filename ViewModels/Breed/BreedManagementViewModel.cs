namespace ClinicManagement.ViewModels.Breed
{
    public class BreedManagementViewModel
    {
        public int SpeciesId { get; set; }

        public string SpeciesName { get; set; } = string.Empty;

        public CreateBreedViewModel CreateBreed { get; set; } = new();

        public UpdateBreedViewModel UpdateBreed { get; set; } = new();

        public List<BreedViewModel> Breeds { get; set; } = new();
    }
}
