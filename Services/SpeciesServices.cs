using ClinicManagement.Context;
using ClinicManagement.DTOs;
using ClinicManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Services
{
    public class SpeciesServices
    {
        private readonly AppDbContext _context;

        public SpeciesServices(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Species>> GetAllSpeciesAsync()
        {
            return await _context.Species
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        public async Task<Species?> GetSpeciesByIdAsync(int id)
        {
            return await _context.Species
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> IsSpeciesExistAsync(
            string name,
            int? excludeId = null)
        {
            string normalizedName = name.Trim().ToLower();

            return await _context.Species.AnyAsync(x =>
                x.Name.ToLower() == normalizedName &&
                (!excludeId.HasValue || x.Id != excludeId.Value));
        }

        public async Task<bool> CreateSpeciesAsync(CreateSpeciesDto dto)
        {
            if (await IsSpeciesExistAsync(dto.Name))
                return false;

            Species species = new()
            {
                Name = dto.Name.Trim()
            };

            _context.Species.Add(species);

            int result = await _context.SaveChangesAsync();

            return result > 0;
        }

        public async Task<bool> UpdateSpeciesAsync(UpdateSpeciesDto dto)
        {
            Species? species = await GetSpeciesByIdAsync(dto.Id);

            if (species == null)
                return false;

            if (await IsSpeciesExistAsync(dto.Name, dto.Id))
                return false;

            species.Name = dto.Name.Trim();

            int result = await _context.SaveChangesAsync();

            return result > 0;
        }

        public async Task<bool> RemoveSpeciesAsync(int speciesId)
        {
            Species? species = await GetSpeciesByIdAsync(speciesId);

            if (species == null)
                return false;

            // Hayvanın doğrudan bu türü kullanıp kullanmadığını kontrol et.
            bool isUsedByAnimal = await _context.Animals
                .AnyAsync(x => x.SpeciesId == speciesId);

            if (isUsedByAnimal)
                return false;

            // Species altındaki ırklardan herhangi biri kullanılıyor mu?
            bool isBreedUsed = await _context.Animals
                .Join(
                    _context.Breeds,
                    animal => animal.BreedId,
                    breed => breed.Id,
                    (animal, breed) => breed
                )
                .AnyAsync(x => x.SpeciesId == speciesId);

            if (isBreedUsed)
                return false;

            _context.Species.Remove(species);

            int result = await _context.SaveChangesAsync();

            return result > 0;
        }
    }
}