namespace ClinicManagement.ViewModels.Breed
{
    public class BreedViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int SpeciesId { get; set; }

        public string SpeciesName { get; set; } = string.Empty;
    }
}
