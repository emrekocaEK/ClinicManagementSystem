using ClinicManagement.Context;
using ClinicManagement.DTOs;
using ClinicManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Services
{
    public class BreedServices
    {
        private readonly AppDbContext _context;

        public BreedServices(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Breed>> GetAllBreedsAsync()
        {
            return await _context.Breeds
                .Include(x => x.Species)
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        public async Task<List<Breed>> GetBreedsBySpeciesIdAsync(
            int speciesId)
        {
            return await _context.Breeds
                .Where(x => x.SpeciesId == speciesId)
                .Include(x => x.Species)
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        public async Task<Breed?> GetBreedByIdAsync(int id)
        {
            return await _context.Breeds
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> IsBreedExistAsync(
            string name,
            int speciesId,
            int? excludeId = null)
        {
            string normalizedName = name.Trim().ToLower();

            return await _context.Breeds.AnyAsync(x =>
                x.Name.ToLower() == normalizedName &&
                x.SpeciesId == speciesId &&
                (!excludeId.HasValue || x.Id != excludeId.Value));
        }

        public async Task<bool> CreateBreedAsync(CreateBreedDto dto)
        {
            bool speciesExists = await _context.Species
                .AnyAsync(x => x.Id == dto.SpeciesId);

            if (!speciesExists)
                return false;

            if (await IsBreedExistAsync(dto.Name, dto.SpeciesId))
                return false;

            Breed breed = new()
            {
                Name = dto.Name.Trim(),
                SpeciesId = dto.SpeciesId
            };

            _context.Breeds.Add(breed);

            int result = await _context.SaveChangesAsync();

            return result > 0;
        }

        public async Task<bool> UpdateBreedAsync(UpdateBreedDto dto)
        {
            Breed? breed = await GetBreedByIdAsync(dto.Id);

            if (breed == null)
                return false;

            bool speciesExists = await _context.Species
                .AnyAsync(x => x.Id == dto.SpeciesId);

            if (!speciesExists)
                return false;

            if (await IsBreedExistAsync(
                dto.Name, dto.SpeciesId, dto.Id))
                return false;

            breed.Name = dto.Name.Trim();
            breed.SpeciesId = dto.SpeciesId;

            int result = await _context.SaveChangesAsync();

            return result > 0;
        }

        public async Task<bool> RemoveBreedAsync(int breedId)
        {
            Breed? breed = await GetBreedByIdAsync(breedId);

            if (breed == null)
                return false;

            // Hayvan tarafından kullanılıyorsa silme.
            bool isUsed = await _context.Animals
                .AnyAsync(x => x.BreedId == breedId);

            if (isUsed)
                return false;

            _context.Breeds.Remove(breed);

            int result = await _context.SaveChangesAsync();

            return result > 0;
        }
    }
}