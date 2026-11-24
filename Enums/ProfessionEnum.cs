using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.Enums
{
    public enum ProfessionEnum
    {
        [Display(Name = "Genel Veteriner Hekimliği")]
        GeneralVeterinaryPractice = 1,

        [Display(Name = "İç Hastalıkları (Dahiliye)")]
            InternalMedicine,

        [Display(Name = "Cerrahi")]
            Surgery,

        [Display(Name = "Doğum ve Jinekoloji")]
            ObstetricsAndGynecology,

        [Display(Name = "Dermatoloji")]
            Dermatology,

        [Display(Name = "Kardiyoloji")]
            Cardiology,

        [Display(Name = "Göz Hastalıkları (Oftalmoloji)")]
            Ophthalmology,

        [Display(Name = "Ortopedi")]
            Orthopedics,

        [Display(Name = "Diş Hekimliği")]
            Dentistry,

        [Display(Name = "Nöroloji")]
            Neurology,

        [Display(Name = "Onkoloji")]
            Oncology,

        [Display(Name = "Anesteziyoloji ve Yoğun Bakım")]
            AnesthesiologyAndCriticalCare,

        [Display(Name = "Acil Veteriner Hekimliği")]
            EmergencyVeterinaryMedicine,

        [Display(Name = "Egzotik Hayvan Hekimliği")]
            ExoticAnimalMedicine,

        [Display(Name = "Kanatlı Hayvan Hastalıkları")]
            AvianMedicine,

        [Display(Name = "At Hekimliği")]
            EquineMedicine,

        [Display(Name = "Büyükbaş Hayvan Hekimliği")]
            BovineMedicine,

        [Display(Name = "Küçükbaş Hayvan Hekimliği")]
            SmallRuminantMedicine,

        [Display(Name = "Radyoloji ve Görüntüleme")]
            DiagnosticImaging,

        [Display(Name = "Laboratuvar ve Patoloji")]
            LaboratoryAndPathology,

        [Display(Name = "Parazitoloji")]
            Parasitology,

        [Display(Name = "Veteriner Beslenme")]
            VeterinaryNutrition
    }
}
