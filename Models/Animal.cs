namespace ClinicManagement.Models
{
    public class Animal
    {
        public int Id { get; set; }
        public int OwnerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int BreedId { get; set; }
        public Breed Breed { get; set; } = null!;
        public int SpeciesId { get; set; }
        public Species Species { get; set; } = null!;
        public DateTime Birth { get; set; } = DateTime.UtcNow;
        public float Weight { get; set; } 
    }
}
