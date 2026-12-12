namespace ClinicManagement.ViewModels.VeterinarianAvailability
{
    public class CreateVeterinarianAvailabilityViewModel
    {
        public DayOfWeek DayOfWeek { get; set; }

        public string DayName { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public TimeOnly StartTime { get; set; } = new(09, 00);

        public TimeOnly EndTime { get; set; } = new(17, 00);
    }
}
