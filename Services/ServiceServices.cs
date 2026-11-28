using ClinicManagement.Context;
using ClinicManagement.DTOs;
using ClinicManagement.Models;
using ClinicManagement.Utility;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Services
{
    public class ServiceServices
    {
        private readonly AppDbContext _context;

        public ServiceServices(AppDbContext context)
        {
            _context = context;
        }

        // create update delete and list methods
        public async Task<Service?> GetServiceByIdAsync(int id)
        {
            return await _context.Services.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> IsServiceExistAsync(string name)
        {
            return await _context.Services.AnyAsync(x => x.Name == name);
        }

        public async Task<List<Service>> GetAllServicesAsync()
        {
            return await _context.Services
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        public async Task<List<Service>> GetActiveServicesAsync()
        {
            return await _context.Services
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        public async Task<List<Service>> GetActiveServicesByClinicIdAsync(
            int clinicId)
        {
            return await _context.Services
                .Where(s =>
                    s.IsActive &&
                    _context.VeterinarianServices.Any(vs =>
                        vs.ServiceId == s.Id &&
                        _context.Veterinarians.Any(v =>
                            v.Id == vs.VeterinarianId &&
                            v.ClinicId == clinicId &&
                            v.User.IsActivate
                        )
                    )
                )
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        public async Task<bool> CreateServiceAsync(CreateServiceDto newService)
        {
            // aynısını eklemesini engelledik
            if (await IsServiceExistAsync(newService.Name)) return false;

            Service newCreatedService = new Service
            {
                Name = newService.Name.Trim(),
                Price = newService.Price,
                Description = newService.Description,
                Duration = newService.Duration,
                IsActive = true,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Services.Add(newCreatedService);

            int result = await _context.SaveChangesAsync();
            return result > 0;
        }

        //public class Service
        //{
        //    public int Id { get; set; }
        //    public string Name { get; set; } = string.Empty;
        //    public float Price { get; set; }
        //    public string Description { get; set; } = string.Empty;
        //    public int Duration { get; set; } // dakika cinsinden süre 
        //    public bool IsActive { get; set; }
        //    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        //}

        public async Task<bool> RemoveServiceAsync(int Service_id)
        {
            // eğer bir kişi appointmentta alıdysa bu service i silemeyiz pasif hale getiririz bir daha alınmaz.

            Service? removedService = await GetServiceByIdAsync(Service_id);

            if (removedService == null) return false;

            bool hasAppointments = await _context.Appointments.AnyAsync(x => x.ServiceId == Service_id);

            if(hasAppointments)
            {
                removedService.IsActive = false;
                removedService.UpdatedAt = DateTime.UtcNow;
                _context.Services.Update(removedService); // diğer taraflarda da bahsettiğim gibi eğer tracking varsa bu gereksiz.
            }
            else
            {
                _context.Services.Remove(removedService);
            }

            int result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> UpdateServiceAsync(UpdateServiceDto newService)
        {
            Service? updatedService = await GetServiceByIdAsync(newService.Id);
            if (updatedService == null) return false;

            updatedService.Name = newService.Name;
            updatedService.Price = newService.Price;
            updatedService.Description = newService.Description;
            updatedService.Duration = newService.Duration;
            updatedService.IsActive = newService.IsActive;
            updatedService.UpdatedAt = DateTime.UtcNow;


            _context.Services.Update(updatedService);

            int result = await _context.SaveChangesAsync();
            return result > 0;
        }
    }
}
