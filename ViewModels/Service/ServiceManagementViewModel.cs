namespace ClinicManagement.ViewModels.Service
{
    public class ServiceManagementViewModel
    {
        public CreateServiceViewModel CreateService { get; set; } = new();

        public UpdateServiceViewModel UpdateService { get; set; } = new();

        public List<ServiceViewModel> Services { get; set; } = new();

        public int TotalServices => Services.Count;

        public int ActiveServices => Services.Count(x => x.IsActive);

        public int PassiveServices => Services.Count(x => !x.IsActive);
    }
}
