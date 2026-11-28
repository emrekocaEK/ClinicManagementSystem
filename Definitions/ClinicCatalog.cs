namespace ClinicManagement.Definitions
{
    public static class ClinicCatalog
    {            
        public record ClinicSeed(
                string Location,
                string Description,
                string ContactAddress,
                string Telephone
            );
        
        // büyük küçük harfe duyarsız hale getirdik içindeki parametre ile çünkü Istanbul ile istanbul aynı yer
        public static readonly Dictionary<string,ClinicSeed> Clinics = 
            new Dictionary<string, ClinicSeed>(StringComparer.OrdinalIgnoreCase)
        {
                ["Pati Veteriner Kliniği"] = new ClinicSeed(
                    Location: "Kadıköy, İstanbul",
                    Description: "Kedi ve köpekler için genel muayene, aşılama ve sağlık hizmetleri.",
                    ContactAddress: "Örnek Mahallesi, Pati Sokak No: 10, Kadıköy / İstanbul",
                    Telephone: "0212 000 00 01"
                ), // ister bu üstte daha anlaşılır şekilde ister alttaki new() ile kısa şekilde yazabiliriz.

                ["Dost Patiler Hayvan Hastanesi"] = new(
                    Location: "Çankaya, Ankara",
                    Description: "Genel veterinerlik, cerrahi müdahale ve laboratuvar hizmetleri.",
                    ContactAddress: "Örnek Caddesi No: 25, Çankaya / Ankara",
                    Telephone: "0312 000 00 02"
                ),

                ["Mavi Pati Veteriner Kliniği"] = new(
                    Location: "Bornova, İzmir",
                    Description: "Evcil hayvanların rutin sağlık kontrolleri ve tedavi hizmetleri.",
                    ContactAddress: "Deneme Sokak No: 15, Bornova / İzmir",
                    Telephone: "0232 000 00 03"
                ),

                ["Can Dostum Veteriner Kliniği"] = new(
                    Location: "Adapazarı, Sakarya",
                    Description: "Evcil hayvanlar için muayene, diş sağlığı ve aşılama hizmetleri.",
                    ContactAddress: "Örnek Bulvarı No: 8, Adapazarı / Sakarya",
                    Telephone: "0264 000 00 04"
                )
            };
    }
}
