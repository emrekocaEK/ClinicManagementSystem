using ClinicManagement.Context;
using ClinicManagement.DTOs;
using ClinicManagement.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.Services
{
    public class ClinicServices
    {
        private readonly AppDbContext _context;

        public ClinicServices(AppDbContext context)
        {
            _context = context;
        }

        // create delete update and list methods

        public async Task<Clinic?> GetClinicByIdAsync(int id)
        {
            return await _context.Clinics.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Clinic?> GetClinicByName(string name) 
        {
            return await _context.Clinics.FirstOrDefaultAsync(x => x.Name == name);
        } 

        public async Task<bool> IsExistClinicById(int id)
        {
            return await _context.Clinics.AnyAsync(x => x.Id == id);
        }

        public async Task<bool> IsExistClinicByName(string name)
        {
            return await _context.Clinics.AnyAsync(x => x.Name == name);
        }

        public async Task<List<Clinic>> GetAllClinicsAsync()
        {
            return await _context.Clinics
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        //public class Clinic
        //{
        //    public int Id { get; set; }
        //    [Required]
        //    public string Name { get; set; } = string.Empty;
        //    [Required]
        //    public string Location { get; set; } = string.Empty;
        //    public string Description { get; set; } = string.Empty;
        //    public string ContactAddress { get; set; } = string.Empty;
        //    public string Telephone { get; set; } = string.Empty;
        //}
        public async Task<bool> CreateClinicAsync(CreateClinicDto newClinic)
        {
            if (await IsExistClinicByName(newClinic.Name))return false;

            Clinic newCreatedClinic = new Clinic
            {
                Name = newClinic.Name,
                Location = newClinic.Location,
                Description = newClinic.Description,
                ContactAddress = newClinic.ContactAddress,
                Telephone = newClinic.Telephone
            };

            await _context.Clinics.AddAsync(newCreatedClinic);
            int result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> UpdateClinicAsync(UpdateClinicDto updatedClinic)
        {
            Clinic? newUpdatedClinic = await GetClinicByIdAsync(updatedClinic.Id);

            if (newUpdatedClinic == null) return false;

            // diğerleriyle aynı isimli klinik olmasın

            bool IsExistClinicSameName = await _context.Clinics.AnyAsync(x => x.Name == updatedClinic.Name && x.Id != updatedClinic.Id);

            if(IsExistClinicSameName) return false;

            newUpdatedClinic.Name = updatedClinic.Name;
            newUpdatedClinic.Location = updatedClinic.Location;
            newUpdatedClinic.Description = updatedClinic.Description;
            newUpdatedClinic.ContactAddress = updatedClinic.ContactAddress;
            newUpdatedClinic.Telephone = updatedClinic.Telephone;

            int result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> RemoveClinicAsync(int id)
        {
            // klinikleri silmeden önce doktorların randevusu var mı o kontrol edilir.
            // bu kliniğe bağlı veterinerler var mı o kontrol edilir.

            Clinic? removedClinic = await GetClinicByIdAsync(id);
            if (removedClinic == null) return false;

            bool HasAppointments = await _context.Appointments.AnyAsync(x=> x.Veterinarian.ClinicId == id);
            if (HasAppointments) return false;

            bool HasVeterinarians = await _context.Veterinarians.AnyAsync(x=> x.ClinicId == id);
            if (HasVeterinarians) return false;

            _context.Clinics.Remove(removedClinic);

            int result = await _context.SaveChangesAsync();
            return result > 0;
        }


    }
}
