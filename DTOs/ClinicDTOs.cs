namespace ClinicManagement.DTOs
{

    //public class Clinic
    //{
    //    public int Id { get; set; }
    //    [Required]
    //    public string Name { get; set; } = string.Empty;
    //    [Required]
    //    public string Location { get; set; } = string.Empty;
    //    public string Description { get; set; } = string.Empty;
    //    public string ContactAddress { get; set; } = string.Empty;
    //    public string Telephone { get; set; } = string.Empty;
    //}
    public class CreateClinicDto
    {
        public string Name { get; set; } = null!;

        public string Location { get; set; } = null!;
        public string Description { get; set; } = null!;

        public string ContactAddress { get; set; } = null!;
        public string Telephone { get; set; } = null!;
    }

    public class UpdateClinicDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string ContactAddress { get; set; } = null!;
        public string Telephone { get; set; } = null!;
    }

}
