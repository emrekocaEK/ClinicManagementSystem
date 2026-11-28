namespace ClinicManagement.Definitions
{
    public record VeterinarianSeed(
         string Name,
         string Surname,
         string Email,
         string Password,
         string PhoneNumber,
         string LicenseNumber
     );

    public static class VeterinarianCatalog
    {
        public static IReadOnlyList<VeterinarianSeed> Veterinarians { get; } =
        [
            new(
                Name: "Ahmet",
                Surname: "Yılmaz",
                Email: "ahmet.yilmaz@example.test",
                Password: "ahmet1234",
                PhoneNumber: "05550000001",
                LicenseNumber: "VET-2026-001"
            ),

            new(
                Name: "Ayşe",
                Surname: "Demir",
                Email: "ayse.demir@example.test",
                Password: "ayse1234",
                PhoneNumber: "05550000002",
                LicenseNumber: "VET-2026-002"
            ),

            new(
                Name: "Mehmet",
                Surname: "Kaya",
                Email: "mehmet.kaya@example.test",
                Password: "mehmet1234",
                PhoneNumber: "05550000003",
                LicenseNumber: "VET-2026-003"
            ),

            new(
                Name: "Elif",
                Surname: "Çelik",
                Email: "elif.celik@example.test",
                Password: "elif1234",
                PhoneNumber: "05550000004",
                LicenseNumber: "VET-2026-004"
            )
        ];
    }
}
