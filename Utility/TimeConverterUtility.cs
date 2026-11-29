namespace ClinicManagement.Utility
{
    public static class TimeConverterUtility
    {
        public static DateTime ConvertToUtc(DateTime localDateTime)
        {
            TimeZoneInfo turkeyTimeZone =
                TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");

            DateTime unspecifiedDateTime = DateTime.SpecifyKind(
                localDateTime,
                DateTimeKind.Unspecified
            );

            return TimeZoneInfo.ConvertTimeToUtc(
                unspecifiedDateTime,
                turkeyTimeZone
            );
        }

        public static DateTime ConvertToLocal(DateTime utcDateTime)
        {
            var timeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");

            return TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, timeZone);
        }
    }
}
