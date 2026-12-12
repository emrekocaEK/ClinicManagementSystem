namespace ClinicManagement.ViewModels.Clinic
{
    public class ClinicViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ContactAddress { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
