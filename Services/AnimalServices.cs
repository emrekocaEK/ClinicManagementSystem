using ClinicManagement.Context;
using ClinicManagement.DTOs;
using ClinicManagement.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.Services
{
    public class AnimalServices
    {
        private readonly AppDbContext _context;

        public AnimalServices(AppDbContext context)
        {
            _context = context;
        }

        // create delete and update and fetch (list) operations (bilerek ingilizce yazıyorum öğrenmek için yapay zeka yok bu kısımlarda :D)

        public async Task<Animal?> GetAnimalById(int id)
        {
            return await _context.Animals.FirstOrDefaultAsync(x => x.Id == id);
        }

        //public class Animal
        //{
        //    public int Id { get; set; }
        //    public int OwnerId { get; set; }
        //    public string Name { get; set; } = string.Empty;
        //    public Breed breed { get; set; } = null!;
        //    public Species species { get; set; } = null!;
        //    public DateTime Birth { get; set; } = DateTime.UtcNow;
        //    public float Weight { get; set; }
        //}

        public async Task<bool> IsBreedbelongsToSpeciesAsync(int breedId, int speciesId)
        {
            return await _context.Breeds
                .AnyAsync(x => x.SpeciesId == speciesId && x.Id == breedId);
        }

        public async Task<bool> CreateAnimalAsync(CreateAnimalDto newAnimal)
        {
            // türe ait ırk kontrolü 
            bool breedsOfSpecies = await IsBreedbelongsToSpeciesAsync(newAnimal.BreedId, newAnimal.SpeciesId);

            if (!breedsOfSpecies) return false; // o türün ırkı değil o yüzden eklemiyoruz.

            Animal createAnimal = new Animal
            {
                OwnerId = newAnimal.OwnerId,
                Name = newAnimal.Name,
                BreedId = newAnimal.BreedId,
                SpeciesId = newAnimal.SpeciesId,
                Birth = newAnimal.Birth,
                Weight = newAnimal.Weight
            };

            await _context.Animals.AddAsync(createAnimal);

            int result = await _context.SaveChangesAsync();

            return result > 0;
        }

        // hayvana randevu aldıysa  
        public async Task<bool> RemoveAnimalAsync(int id)
        {
            Animal? removedAnimal = await GetAnimalById(id);

            if (removedAnimal == null) return false;

            _context.Animals.Remove(removedAnimal);

            int result = await _context.SaveChangesAsync();

            return result > 0;
        }

        //        public class UpdateAnimalDto
        //{
        //    [Required]
        //    public int Id { get; set; }
        //    [Required]
        //    public string Name { get; set; } = null!;
        //    [Required]
        //    public Breed Breed { get; set; } = null!;
        //    [Required]
        //    public Species Species { get; set; } = null!;
        //    [Required]
        //    public DateTime Birth { get; set; }
        //    [Required]
        //    public float Weight { get; set; }
        //}

        public async Task<bool> UpdateAnimalAsync(UpdateAnimalDto updatedAnimal)
        {
            Animal? newUpdatedAnimal = await GetAnimalById(updatedAnimal.Id);

            if(newUpdatedAnimal == null) return false;

            bool breedsOfSpecies = await IsBreedbelongsToSpeciesAsync(updatedAnimal.BreedId, updatedAnimal.SpeciesId);

            if(!breedsOfSpecies) return false;

            newUpdatedAnimal.Name = updatedAnimal.Name;
            newUpdatedAnimal.BreedId = updatedAnimal.BreedId;
            newUpdatedAnimal.SpeciesId = updatedAnimal.SpeciesId;
            newUpdatedAnimal.Birth = updatedAnimal.Birth;
            newUpdatedAnimal.Weight = updatedAnimal.Weight;

            _context.Animals.Update(newUpdatedAnimal); // ileride NoTracking eklememize karşın bunu kullanıyorum yoksa default tracking(takip) var.

            int result = await _context.SaveChangesAsync();

            return result > 0;
        }


        // sayfaya gelince eğer içinden gerekli bir şeyler varsa Include ile dahil etmeyi unutma.
        public async Task<List<Animal>> GetUserAnimalsByIdAsync(int userId)
        {
            return await _context.Animals
                .Where(x => x.OwnerId == userId)
                .Include(x => x.Breed)
                .Include(x => x.Species)
                .ToListAsync();
        }

        // ilerde kullanmak istersek türe göre sınıflandırmak için bu alttakini kullanırız belki
        public async Task<List<Animal>> GetAnimalsBySpecies(Species species)
        {
            return await _context.Animals.Where(x=> x.Species == species).ToListAsync();
        }

        public async Task<List<Animal>> getAllAnimals()
        {
            return await _context.Animals.ToListAsync();
        }

        // kullanıcının belirli türdeki hayvanlarını listeleme ileride belki işe yarar.
        public async Task<List<Animal>> GetUserAnimalsBySpeciesAsync(int userId, Species species)
        {
            return await _context.Animals
                .Where(x => x.OwnerId == userId && x.Species == species)
                .ToListAsync();
        }


        // daha diğer servisleri eklemedim şimdilik bu kısımda duruyor.
        public async Task<List<Species>> GetAllSpeciesAsync()
        {
            return await _context.Species
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        public async Task<List<Breed>> GetAllBreedsAsync()
        {
            return await _context.Breeds
                .OrderBy(x => x.Name)
                .ToListAsync();
        }


    }
}
