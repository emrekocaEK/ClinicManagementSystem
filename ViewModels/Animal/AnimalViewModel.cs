namespace ClinicManagement.ViewModels.Animal
{
    public class AnimalViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string BreedName { get; set; } = string.Empty;

        public string SpeciesName { get; set; } = string.Empty;

        public DateTime Birth { get; set; }

        public float Weight { get; set; }
    }
}
