namespace ClinicManagement.ViewModels.Veterinarian
{
    public class VeterinarianRevenueViewModel
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string ProfessionName { get; set; } = string.Empty;

        public string ClinicName { get; set; } = string.Empty;

        public string ClinicLocation { get; set; } = string.Empty;

        public string ClinicTelephone { get; set; } = string.Empty;

        public float TotalRevenue { get; set; }
    }
}
