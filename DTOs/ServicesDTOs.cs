namespace ClinicManagement.DTOs
{

    //public class Service
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; } = string.Empty;
    //    public float Price { get; set; }
    //    public string Description { get; set; } = string.Empty;
    //    public int Duration { get; set; } // dakika cinsinden süre 
    //    public bool IsActive { get; set; }
    //    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    //}

    // IsActive eklemeye gerek yok başta aktif oluyor zaten
    public class CreateServiceDto
    {
        public string Name { get; set; } = string.Empty;
        public float Price { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Duration { get; set; } 
    }

    public class UpdateServiceDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public float Price { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Duration { get; set; } 
        public bool IsActive { get; set; }
    }


}
