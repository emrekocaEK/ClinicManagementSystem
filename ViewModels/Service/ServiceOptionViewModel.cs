namespace ClinicManagement.ViewModels.Service
{
    public class ServiceOptionViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public float Price { get; set; }

        public int Duration { get; set; }
    }
}
