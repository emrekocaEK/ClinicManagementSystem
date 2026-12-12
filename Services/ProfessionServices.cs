using ClinicManagement.Context;
using ClinicManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Services
{
    public class ProfessionServices
    {
        private readonly AppDbContext _context;

        public ProfessionServices(AppDbContext context)
        {
            _context = context;
        }
        // fazla metot yazmayacağım ödeve dahil olmadığı için sadece hepsini çekmek için bir metot.
        public async Task<List<Profession>> GetAllProfessionsAsync()
        {
            return await _context.Professions
                .OrderBy(x => x.Name)
                .ToListAsync();
        }
    }
}
