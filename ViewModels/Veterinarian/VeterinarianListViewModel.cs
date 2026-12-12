namespace ClinicManagement.ViewModels.Veterinarian
{
    public class VeterinarianListItemViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string ProfessionName { get; set; } = string.Empty;
        public string ClinicName { get; set; } = string.Empty;
    }
}
