using ClinicManagement.Context;
using ClinicManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Services
{
    public class ClinicServiceServices
    {
        private readonly AppDbContext _context;

        public ClinicServiceServices(AppDbContext context)
        {
            _context = context;
        }
        // create update delete and list methods will be implemented here.

        public async Task<bool> AddServiceToClinicAsync(int serviceId, int clinicId)
        {
            await _context.ClinicServices.AddAsync(new ClinicService
            {
                ServiceId = serviceId,
                ClinicId = clinicId
            });

            int result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> RemoveServiceFromClinicAsync(int serviceId, int clinicId)
        {
            ClinicService? removedService = await _context.ClinicServices
                .FirstOrDefaultAsync(x=> x.ServiceId == serviceId && x.ClinicId == clinicId);

            if (removedService == null) return false;

            _context.ClinicServices.Remove(removedService);

            int result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<List<ClinicService>> GetServicesByClinicIdAsync(int clinicId)
        {
            return await _context.ClinicServices
                .Where(x => x.ClinicId == clinicId)
                .Include(x => x.Service)
                .ToListAsync();
        }

        public async Task<List<Service>> GetActiveServicesByClinicIdAsync(
            int clinicId)
        {
            return await _context.ClinicServices
                .Where(x =>
                    x.ClinicId == clinicId &&
                    x.Service.IsActive)
                .Select(x => x.Service)
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

    }
}
