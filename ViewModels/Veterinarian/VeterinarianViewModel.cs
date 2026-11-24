using ClinicManagement.ViewModels.Account;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.ViewModels.Veterinarian
{
    public class OptionVeterinarianViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string ProfessionName { get; set; } = string.Empty;
        public string ClinicName { get; set; } = string.Empty;
    }

}
