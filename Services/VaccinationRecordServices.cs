using ClinicManagement.Context;
using ClinicManagement.DTOs;
using ClinicManagement.Enums;
using ClinicManagement.Models;
using ClinicManagement.Utility;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Services
{
    public class VaccinationRecordServices : Controller
    {
        private readonly AppDbContext _context;

        public VaccinationRecordServices(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        // add remove and list methods for vaccination records

        public async Task<VaccinationRecord?> GetVaccinationRecordByIdAsync(int id)
        {
            return await _context.VaccinationRecords.Include(x => x.Animal)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> IsExistVaccinationRecordAsync(int id)
        {
            return await _context.VaccinationRecords.AnyAsync(x => x.Id == id);
        }


        //public class VaccinationRecord
        //{
        //    public int Id { get; set; }
        //    public int AnimalId { get; set; }
        //    public Animal Animal { get; set; } = null!;
        //    public string VaccineName { get; set; } = null!;
        //    public DateTime ApplicationDate { get; set; }
        //    public DateTime? NextDoseDate { get; set; } // belki son aşıdır boş olabilir.
        //}
        public async Task<bool> CreateVaccinationRecordAsync(
            CreateVaccinationRecordDto newVaccinationRecord)
        {
            if (newVaccinationRecord.NextDoseDate < newVaccinationRecord.ApplicationDate) 
                return false;

            //        public class VaccinationRecord
            //{
            //    public int Id { get; set; }
            //    public int AnimalId { get; set; }
            //    public Animal Animal { get; set; } = null!;
            //    public int VeterinarianId { get; set; }
            //    public Veterinarian Veterinarian { get; set; } = null!;
            //    public int? AppointmentId { get; set; }
            //    public Appointment? Appointment { get; set; }
            //    public string VaccineName { get; set; } = null!;
            //    public DateTime ApplicationDate { get; set; }
            //    public DateTime? NextDoseDate { get; set; } // belki son aşıdır boş olabilir.
            //}

            var appointmentInfo = await _context.Appointments
                .Where(x => x.Id == newVaccinationRecord.AppointmentId &&
                            x.State == AppointmentStateEnum.Confirmed)
                .Select(x => new
                {
                    x.AnimalId,
                    x.VeterinarianId
                })
                .FirstOrDefaultAsync();

            if (appointmentInfo == null)
                return false;

            // veritabanına utc haline dönüştürmemiz için Utilizerdaki fonksiyonu kullanıyoruz 
            DateTime applicationDateUtc =
                TimeConverterUtility.ConvertToUtc(newVaccinationRecord.ApplicationDate);

            DateTime? nextDoseDateUtc =
                newVaccinationRecord.NextDoseDate.HasValue
                    ? TimeConverterUtility.ConvertToUtc(newVaccinationRecord.NextDoseDate.Value) : null;

            VaccinationRecord vaccinationRecord = new VaccinationRecord
            {
                AnimalId = appointmentInfo.AnimalId,
                VeterinarianId = appointmentInfo.VeterinarianId,
                AppointmentId = newVaccinationRecord.AppointmentId,
                VaccineName = newVaccinationRecord.VaccineName,
                ApplicationDate = applicationDateUtc,
                NextDoseDate = nextDoseDateUtc
            };

            await _context.VaccinationRecords.AddAsync(vaccinationRecord);

            int result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> UpdateVaccinationRecordAsync(
            UpdateVaccinationRecordDto updatedVaccinationRecord)
        {
            if (updatedVaccinationRecord.NextDoseDate < updatedVaccinationRecord.ApplicationDate)
                return false;

            VaccinationRecord? updatedRecord = await GetVaccinationRecordByIdAsync(updatedVaccinationRecord.Id);
            if (updatedRecord == null)
                return false;

            updatedRecord.VaccineName = updatedVaccinationRecord.VaccineName;
            updatedRecord.ApplicationDate = updatedVaccinationRecord.ApplicationDate;
            updatedRecord.NextDoseDate = updatedVaccinationRecord.NextDoseDate;

            // if tracking is not enabled you must use update method

            _context.VaccinationRecords.Update(updatedRecord);

            int result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<List<VaccinationRecord>> GetVaccinationRecordByAnimalIdAsync(int animalId)
        {
            return await _context.VaccinationRecords
                .Where(x => x.AnimalId == animalId)
                .Include(x => x.Animal)
                .OrderByDescending(x => x.ApplicationDate)
                .ToListAsync();
        }

        public async Task<List<VaccinationRecord>> GetVaccinationRecordsByUserIdAsync(int userId)
        {
            return await _context.VaccinationRecords
                .Where(x => x.Animal.OwnerId == userId)
                .Include(x => x.Animal)
                .OrderByDescending(x => x.ApplicationDate)
                .ToListAsync();
        }

        public async Task<List<VaccinationRecord>> GetVaccinationRecordsByAnimalIdAsync(int animalId)
        {
            return await _context.VaccinationRecords
                .Where(x => x.AnimalId == animalId)
                .Include(x => x.Animal)
                .OrderByDescending(x => x.ApplicationDate)
                .ToListAsync();
        }

        public async Task<List<VaccinationRecord>> GetAllVaccinationRecordsAsync()
        {
            return await _context.VaccinationRecords
                .Include(x => x.Animal)
                .OrderByDescending(x => x.ApplicationDate)
                .ToListAsync();
        }


    }
}
