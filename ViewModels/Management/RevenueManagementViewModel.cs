using ClinicManagement.ViewModels.Service;
using ClinicManagement.ViewModels.Veterinarian;

namespace ClinicManagement.ViewModels.Management
{
    public class RevenueManagementViewModel
    {
        public List<ServiceRevenueViewModel> Services { get; set; } = new();

        public List<VeterinarianRevenueViewModel> Veterinarians { get; set; } = new();
    }
}
