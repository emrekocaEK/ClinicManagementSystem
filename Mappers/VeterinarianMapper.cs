using ClinicManagement.DTOs;
using ClinicManagement.Models;
using ClinicManagement.ViewModels.Appointment;
using ClinicManagement.ViewModels.Veterinarian;
using ClinicManagement.ViewModels.VeterinarianAvailability;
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
                ClinicId = model.ClinicId,

                Availabilities = model.Availabilities.Select(x =>
                    new CreateVeterinarianAvailabilityDto
                    {
                        DayOfWeek = x.DayOfWeek,
                        StartTime = x.StartTime,
                        EndTime = x.EndTime
                    }).ToList()
            };
        }

        public static List<VeterinarianListItemViewModel> ToListViewModel(
            List<Veterinarian> veterinarians)
        {
            return veterinarians.Select(x => new VeterinarianListItemViewModel
            {
                Id = x.Id,
                FullName = x.FullName,
                ProfessionName = x.ProfessionName,
                ClinicName = x.Clinic.Name
            }).ToList();
        }

        public static List<CreateVeterinarianAvailabilityViewModel>
            GetDefaultAvailabilities()
        {
            return Enum.GetValues<DayOfWeek>()
                .OrderBy(x => x == DayOfWeek.Sunday ? 7 : (int)x)
                .Select(x => new CreateVeterinarianAvailabilityViewModel
                {
                    DayOfWeek = x,
                    DayName = x switch
                    {
                        DayOfWeek.Monday => "Pazartesi",
                        DayOfWeek.Tuesday => "Salı",
                        DayOfWeek.Wednesday => "Çarşamba",
                        DayOfWeek.Thursday => "Perşembe",
                        DayOfWeek.Friday => "Cuma",
                        DayOfWeek.Saturday => "Cumartesi",
                        DayOfWeek.Sunday => "Pazar",
                        _ => string.Empty
                    },
                    IsActive = false,
                    StartTime = new TimeOnly(09, 00),
                    EndTime = new TimeOnly(17, 00)
                }).ToList();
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

        public static UpdateVeterinarianDto ToUpdateDto(
    UpdateVeterinarianViewModel model)
        {
            return new UpdateVeterinarianDto
            {
                Id = model.Id,

                Name = model.Name,
                Surname = model.Surname,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,

                ProfessionId = model.ProfessionId,
                LicenseNumber = model.LicenseNumber,
                ClinicId = model.ClinicId,

                Availabilities = model.Availabilities.Select(x =>
                    new UpdateVeterinarianAvailabilityDto
                    {
                        Id = x.Id,
                        DayOfWeek = x.DayOfWeek,
                        StartTime = x.StartTime,
                        EndTime = x.EndTime
                    }).ToList()
            };
        }

    }
}
