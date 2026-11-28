using ClinicManagement.Enums;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace ClinicManagement.Definitions
{
    public static class ProfessionCatalog
    {
        public static IReadOnlyList<string> Professions { get; } =
            Enum.GetValues<ProfessionEnum>()
                .Select(GetDisplayName)
                .ToList();

        private static string GetDisplayName(ProfessionEnum profession)
        {
            var member = typeof(ProfessionEnum)
                .GetMember(profession.ToString())
                .FirstOrDefault();

            return member?
                .GetCustomAttribute<DisplayAttribute>()?
                .GetName() ?? profession.ToString();
        }
    }
}
