namespace ClinicManagement.Definitions
{
    public static class AnimalCatalog
    {
        public static IReadOnlyDictionary<string, IReadOnlyList<string>>
            BreedsBySpecies
        { get; } =
            new Dictionary<string, IReadOnlyList<string>>(
                StringComparer.OrdinalIgnoreCase)
            {
                ["Other"] = 
                [
                "Other"
                ],

                ["Cat"] =
                [
                "Tabby",
                "British Shorthair",
                "Scottish Fold",
                "Persian",
                "Siamese",
                "Van Cat",
                "Maine Coon"
                ],

                ["Dog"] =
                [
                "Golden Retriever",
                "Labrador Retriever",
                "German Shepherd",
                "Poodle",
                "Beagle",
                "French Bulldog",
                "Rottweiler",
                "Mixed"
                ],

                ["Bird"] =
                [
                "Budgerigar",
                "Cockatiel",
                "Canary",
                "African Grey Parrot",
                "Lovebird"
                ],

                ["Rabbit"] =
                [
                "Holland Lop",
                "Angora",
                "Rex",
                "Dutch"
                ],

                ["Rodent"] =
                [
                "Syrian Hamster",
                "Dwarf Hamster",
                "Guinea Pig",
                "Chinchilla",
                "Gerbil"
                ],

                ["Reptile"] =
                [
                "Leopard Gecko",
                "Bearded Dragon",
                "Iguana",
                "Corn Snake",
                "Tortoise"
                ]
            };
    }
}
