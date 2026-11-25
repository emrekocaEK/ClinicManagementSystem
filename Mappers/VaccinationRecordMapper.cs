using ClinicManagement.Models;
using ClinicManagement.ViewModels.Vaccine;

namespace ClinicManagement.Mappers
{
    public static class VaccinationRecordMapper
    {
        public static VaccinationRecordViewModel ToViewModel(
            VaccinationRecord record)
        {
            return new VaccinationRecordViewModel
            {
                Id = record.Id,

                AnimalName = record.Animal.Name,

                VaccineName = record.VaccineName,

                ApplicationDate = record.ApplicationDate,

                NextDoseDate = record.NextDoseDate
            };
        }
    }
}
