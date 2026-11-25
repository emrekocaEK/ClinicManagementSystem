using ClinicManagement.DTOs;
using ClinicManagement.Models;
using ClinicManagement.ViewModels.Appointment;
using ClinicManagement.ViewModels.Veterinarian;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicManagement.Mappers
{
    public static class VeterinarianMapper
    {
        public static CreateVeterinarianDto ToCreateDto(
            CreateVeterinarianViewModel model)
        {
            return new CreateVeterinarianDto
            {
                NewUser = new CreateUserDto
                {
                    Name = model.User.Name,
                    Surname = model.User.Surname,
                    Email = model.User.Email,
                    Password = model.User.Password,
                    PhoneNumber = model.User.PhoneNumber
                },

                ProfessionId = model.ProfessionId,
                LicenseNumber = model.LicenseNumber,
                ClinicId = model.ClinicId
            };
        }

        public static VeterinarianOptionViewModel ToOption(
            Veterinarian veterinarian)
        {
            return new VeterinarianOptionViewModel
            {
                Id = veterinarian.Id,
                FullName = veterinarian.FullName,
                ProfessionName = veterinarian.ProfessionName,
                ClinicName = veterinarian.Clinic.Name
            };
        }

    }
}
