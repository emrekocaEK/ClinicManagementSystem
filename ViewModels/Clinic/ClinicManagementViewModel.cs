namespace ClinicManagement.ViewModels.Clinic
{
    public class ClinicManagementViewModel
    {
        public CreateClinicViewModel CreateClinic { get; set; } = new();

        public UpdateClinicViewModel UpdateClinic { get; set; } = new();

        public List<ClinicViewModel> Clinics { get; set; } = new();

        public int TotalClinics => Clinics.Count;

        public int ActiveClinics => Clinics.Count(x => x.IsActive);

        public int PassiveClinics => Clinics.Count(x => !x.IsActive);
    }
}
