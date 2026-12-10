namespace ClinicManagement.ViewModels.Species
{
    public class SpeciesManagementViewModel
    {
        public CreateSpeciesViewModel CreateSpecies { get; set; } = new();

        public UpdateSpeciesViewModel UpdateSpecies { get; set; } = new();

        public List<SpeciesViewModel> Species { get; set; } = new();
    }
}
