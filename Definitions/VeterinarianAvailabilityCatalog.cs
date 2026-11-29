namespace ClinicManagement.Definitions
{
    public record VeterinarianAvailabilitySeed(
        DayOfWeek DayOfWeek,
        TimeOnly StartTime,
        TimeOnly EndTime
    );

    public static class VeterinarianAvailabilityCatalog
    {
        public static IReadOnlyDictionary<int, IReadOnlyList<VeterinarianAvailabilitySeed>> Schedules { get; } =
            new Dictionary<int, IReadOnlyList<VeterinarianAvailabilitySeed>>
            {
                // Program 0
                [0] = new List<VeterinarianAvailabilitySeed>
                {
                new(DayOfWeek.Monday,    new(9, 0),  new(12, 0)),
                new(DayOfWeek.Monday,    new(13, 0), new(17, 0)),

                new(DayOfWeek.Tuesday,   new(9, 0),  new(12, 0)),
                new(DayOfWeek.Tuesday,   new(13, 0), new(17, 0)),

                new(DayOfWeek.Thursday,  new(10, 0), new(13, 0)),
                new(DayOfWeek.Thursday,  new(14, 0), new(18, 0)),

                new(DayOfWeek.Friday,    new(9, 0),  new(12, 0)),
                new(DayOfWeek.Friday,    new(13, 0), new(17, 0)),

                new(DayOfWeek.Saturday,  new(9, 0),  new(13, 0))
                },

                // Program 1
                [1] = new List<VeterinarianAvailabilitySeed>
                {
                new(DayOfWeek.Monday,    new(10, 0), new(13, 0)),
                new(DayOfWeek.Monday,    new(14, 0), new(18, 0)),

                new(DayOfWeek.Wednesday, new(9, 0),  new(12, 0)),
                new(DayOfWeek.Wednesday, new(13, 0), new(17, 0)),

                new(DayOfWeek.Thursday,  new(9, 0),  new(12, 0)),
                new(DayOfWeek.Thursday,  new(13, 0), new(17, 0)),

                new(DayOfWeek.Saturday,  new(9, 0),  new(13, 0))
                },

                // Program 2
                [2] = new List<VeterinarianAvailabilitySeed>
                {
                new(DayOfWeek.Tuesday,   new(9, 0),  new(12, 0)),
                new(DayOfWeek.Tuesday,   new(13, 0), new(17, 0)),

                new(DayOfWeek.Wednesday, new(10, 0), new(13, 0)),
                new(DayOfWeek.Wednesday, new(14, 0), new(18, 0)),

                new(DayOfWeek.Friday,    new(9, 0),  new(12, 0)),
                new(DayOfWeek.Friday,    new(13, 0), new(17, 0)),

                new(DayOfWeek.Saturday,  new(9, 0),  new(13, 0))
                },

                // Program 3
                [3] = new List<VeterinarianAvailabilitySeed>
                {
                new(DayOfWeek.Monday,    new(9, 0),  new(12, 0)),
                new(DayOfWeek.Monday,    new(13, 0), new(17, 0)),

                new(DayOfWeek.Tuesday,   new(10, 0), new(13, 0)),
                new(DayOfWeek.Tuesday,   new(14, 0), new(18, 0)),

                new(DayOfWeek.Thursday,  new(9, 0),  new(12, 0)),
                new(DayOfWeek.Thursday,  new(13, 0), new(17, 0)),

                new(DayOfWeek.Friday,    new(10, 0), new(13, 0)),
                new(DayOfWeek.Friday,    new(14, 0), new(18, 0))
                }
            };
    }
}
