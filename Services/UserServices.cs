using ClinicManagement.Context;
using ClinicManagement.DTOs;
using ClinicManagement.Models;
using Microsoft.EntityFrameworkCore;
using ClinicManagement.Utility;

namespace ClinicManagement.Services
{
    public class UserServices
    {
        private readonly AppDbContext _context;

        public UserServices(AppDbContext context)
        {
            _context = context;
        }

        // create update delete and list methods
        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> IsUserExistAsync(string email)
        {
            return await _context.Users.AnyAsync(x => x.Email == email);
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users
                .Include(x=> x.Role)
                .FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task<bool> CreateUserAsync(CreateUserDto newUser)
        {
            string email = newUser.Email.Trim().ToLowerInvariant();

            if (await IsUserExistAsync(email))
                return false;

            // Yeni kayıtların varsayılan rolü Member olacak.
            Role? memberRole = await _context.Roles
                .FirstOrDefaultAsync(x => x.Name == "Member");

            if (memberRole == null)
                throw new InvalidOperationException("Member rolü bulunamadı.");

            User newCreatedUser = new User
            {
                Name = newUser.Name.Trim(),
                Surname = newUser.Surname.Trim(),
                Email = email,
                Password = HashUtility.hashPassword(newUser.Password),
                PhoneNumber = newUser.PhoneNumber,
                RoleId = memberRole.Id,
                IsActivate = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(newCreatedUser);

            int result = await _context.SaveChangesAsync();

            return result > 0;
        }

        public async Task<bool> RemoveUserAsync(int user_id)
        {
            User? removedUser = await GetUserByIdAsync(user_id);

            if(removedUser == null) return false;

            _context.Users.Remove(removedUser);

            int result = await _context.SaveChangesAsync();

            return result > 0;
        }

        public async Task<bool> UpdateUserAsync(UpdateUserDto newUser)
        {
            User? updatedUser = await GetUserByIdAsync(newUser.Id);
            if(updatedUser == null) return false;

            updatedUser.Name = newUser.Name;
            updatedUser.Surname = newUser.Surname;
            updatedUser.PhoneNumber = newUser.PhoneNumber;
            updatedUser.Email = newUser.Email;
            updatedUser.Password = HashUtility.hashPassword(newUser.Password);


            _context.Users.Update(updatedUser);

            int result = await _context.SaveChangesAsync();

            return result > 0;
        }
    }
}
