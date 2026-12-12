using ClinicManagement.DTOs;
using ClinicManagement.Models;
using ClinicManagement.ViewModels.Clinic;

namespace ClinicManagement.Mappers
{
    public static class ClinicMapper
    {
        // Entity -> görüntüleme
        public static ClinicViewModel ToViewModel(Clinic clinic)
        {
            return new ClinicViewModel
            {
                Id = clinic.Id,
                Name = clinic.Name,
                Location = clinic.Location,
                Description = clinic.Description,
                ContactAddress = clinic.ContactAddress,
                Telephone = clinic.Telephone,
                IsActive = clinic.IsActive
            };
        }


        // Entity -> Update ViewModel
        public static UpdateClinicViewModel ToUpdateViewModel(
            Clinic clinic)
        {
            return new UpdateClinicViewModel
            {
                Id = clinic.Id,
                Name = clinic.Name,
                Location = clinic.Location,
                Description = clinic.Description,
                ContactAddress = clinic.ContactAddress,
                Telephone = clinic.Telephone
            };
        }


        // Create ViewModel -> Create DTO
        public static CreateClinicDto ToCreateDto(
            CreateClinicViewModel model)
        {
            return new CreateClinicDto
            {
                Name = model.Name,
                Location = model.Location,
                Description = model.Description,
                ContactAddress = model.ContactAddress,
                Telephone = model.Telephone
            };
        }


        // Update ViewModel -> Update DTO
        public static UpdateClinicDto ToUpdateDto(
            UpdateClinicViewModel model)
        {
            return new UpdateClinicDto
            {
                Id = model.Id,
                Name = model.Name,
                Location = model.Location,
                Description = model.Description,
                ContactAddress = model.ContactAddress,
                Telephone = model.Telephone
            };
        }

        public static OptionClinicViewModel ToOption(Clinic clinic)
        {
            return new OptionClinicViewModel
            {
                Id = clinic.Id,
                Name = clinic.Name,
                Location = clinic.Location,
                ContactAddress = clinic.ContactAddress
            };
        }


    }
}
