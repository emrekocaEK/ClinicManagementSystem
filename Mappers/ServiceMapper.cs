using ClinicManagement.DTOs;
using ClinicManagement.Models;
using ClinicManagement.ViewModels.Service;

namespace ClinicManagement.Mappers
{
    public static class ServiceMapper
    {
        public static ServiceOptionViewModel ToOption(Service service)
        {
            return new ServiceOptionViewModel
            {
                Id = service.Id,
                Name = service.Name,
                Description = service.Description,
                Price = service.Price,
                Duration = service.Duration
            };
        }

        public static ServiceViewModel ToViewModel(Service service)
        {
            return new ServiceViewModel
            {
                Id = service.Id,
                Name = service.Name,
                Description = service.Description,
                Price = service.Price,
                Duration = service.Duration,
                IsActive = service.IsActive
            };
        }

        public static CreateServiceDto ToCreateDto(
            CreateServiceViewModel viewModel)
        {
            return new CreateServiceDto
            {
                Name = viewModel.Name.Trim(),
                Price = viewModel.Price,
                Description = viewModel.Description,
                Duration = viewModel.Duration
            };
        }

        public static UpdateServiceDto ToUpdateDto(
            UpdateServiceViewModel viewModel)
        {
            return new UpdateServiceDto
            {
                Id = viewModel.Id,
                Name = viewModel.Name.Trim(),
                Price = viewModel.Price,
                Description = viewModel.Description,
                Duration = viewModel.Duration,
                IsActive = viewModel.IsActive
            };
        }
    }
}
