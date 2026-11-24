using ClinicManagement.Context;
using ClinicManagement.DTOs;
using ClinicManagement.Models;
using ClinicManagement.Utility;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Services
{
    public class RoleServices
    {
        private readonly AppDbContext _context;

        public RoleServices(AppDbContext context)
        {
            _context = context;
        }
        //public class Role
        //{
        //    public int Id { get; set; }
        //    public string Name { get; set; } = string.Empty;
        //    public string Description { get; set; } = string.Empty;
        //    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        //}

        public async Task<Role?> GetRoleByIdAsync(int id)
        {
            return await _context.Roles.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> IsRoleExistByNameAsync(string name)
        {
            return await _context.Roles.AnyAsync(x => x.Name == name);
        }

        public async Task<bool> IsRoleExistByIdAsync(int id)
        {
            return await _context.Roles.AnyAsync(x => x.Id == id);
        }

        public async Task<Role?> GetRoleByNameAsync(string name)
        {
            return await _context.Roles.FirstOrDefaultAsync(x => x.Name == name);
        }

        public async Task<bool> CreateRoleAsync(CreateRoleDto newRole)
        {

            if (await IsRoleExistByNameAsync(newRole.Name))
                return false;

            Role newCreatedRole = new Role
            {
                Name = newRole.Name,
                Description = newRole.Description,
                UpdatedAt = DateTime.UtcNow

            };

            _context.Roles.Add(newCreatedRole);

            int result = await _context.SaveChangesAsync();

            return result > 0;
        }

        public async Task<bool> RemoveRoleAsync(int role_id)
        {
            Role? removedRole = await GetRoleByIdAsync(role_id);

            if (removedRole == null) return false;

            _context.Roles.Remove(removedRole);

            int result = await _context.SaveChangesAsync();

            return result > 0;
        }

        public async Task<bool> UpdateRoleAsync(UpdateRoleDto newRole)
        {
            Role? updatedRole = await GetRoleByIdAsync(newRole.Id);
            if (updatedRole == null) return false;

            updatedRole.Name = newRole.Name;
            updatedRole.Description = newRole.Description;
            updatedRole.UpdatedAt = DateTime.UtcNow;

            _context.Roles.Update(updatedRole);

            int result = await _context.SaveChangesAsync();

            return result > 0;
        }


    }
}
