using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.DTOs
{

    //public class Animal
    //{
    //    public int Id { get; set; }
    //    public int Owner_Id { get; set; }
    //    public string Name { get; set; } = string.Empty;
    //    public Breed breed { get; set; } = null!;
    //    public Species species { get; set; } = null!;
    //    public DateTime Birth { get; set; } = DateTime.UtcNow;
    //    public float Weight { get; set; }
    //}
    public class CreateAnimalDto
    {
        [Required]
        public int OwnerId { get; set; }
        [Required]
        public string Name { get; set; } = null!;
        [Required]
        public int BreedId { get; set; }
        [Required]
        public int SpeciesId { get; set; }
        [Required]
        public DateTime Birth { get; set; }
        [Required]
        public float Weight { get; set; }
    }

    public class UpdateAnimalDto
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = null!;
        [Required]
        public int BreedId { get; set; }
        [Required]
        public int SpeciesId { get; set; }
        [Required]
        public DateTime Birth { get; set; }
        [Required]
        public float Weight { get; set; }
    }
}
