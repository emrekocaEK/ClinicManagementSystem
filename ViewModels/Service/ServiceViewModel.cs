namespace ClinicManagement.ViewModels.Service
{
    public class ServiceViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public float Price { get; set; }
        public int Duration { get; set; }
        public bool IsActive { get; set; }
    }
}
