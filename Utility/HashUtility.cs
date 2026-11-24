namespace ClinicManagement.Utility
{
    public static class HashUtility
    {
        public static bool checkPassword(string cryptPass, string normalPass)
        {
            try
            {
                // BCrypt, hash'in içindeki tuzu (salt) otomatik okur ve normal şifreyle eşleşip eşleşmediğini kontrol eder.
                return BCrypt.Net.BCrypt.Verify(normalPass, cryptPass);
            }
            catch
            {
                // Eğer cryptPass geçerli bir BCrypt formatı değilse hata fırlatmasını engelliyoruz
                return false;
            }
        }

        public static string hashPassword(string normalPass)
        {
            // Şifreyi rastgele bir tuz ekleyerek geri döndürülemez (hash) hale getirir
            return BCrypt.Net.BCrypt.HashPassword(normalPass);
        }
    }
}
