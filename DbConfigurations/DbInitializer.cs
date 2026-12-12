using ClinicManagement.Context;
using ClinicManagement.Definitions;
using ClinicManagement.Enums;
using ClinicManagement.Models;
using ClinicManagement.Utility;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.DbConfigurations
{
    public class DbInitializer
    {
        List<Service> defaultServices = new()
    {
        new Service
        {
            Name = "Genel Muayene",
            Description = "Genel sağlık kontrolü ve fiziksel muayene.",
            Price = 750f,
            Duration = 30,
            IsActive = true,
            UpdatedAt = DateTime.UtcNow
        },

        new Service
        {
            Name = "Aşı Uygulaması",
            Description = "Hayvanın ihtiyacına uygun aşı uygulaması.",
            Price = 500f,
            Duration = 20,
            IsActive = true,
            UpdatedAt = DateTime.UtcNow
        },

        new Service
        {
            Name = "Diş Muayenesi",
            Description = "Ağız ve diş sağlığının kontrolü.",
            Price = 600f,
            Duration = 30,
            IsActive = true,
            UpdatedAt = DateTime.UtcNow
        },

        new Service
        {
            Name = "Laboratuvar Testi",
            Description = "Laboratuvar incelemesi ve test işlemleri.",
            Price = 900f,
            Duration = 30,
            IsActive = true,
            UpdatedAt = DateTime.UtcNow
        }
    };
        // use the services for configure first building 
        // for example userservices, roleservices add base structs 
        // services should be readonly because we will use them for create base we shouldnt change them
        private readonly AppDbContext _context;

        public DbInitializer(AppDbContext context)
        {
            _context = context;
        }

        // temel yapılar alt kısımda initialize edilecek ve temel bileşenler oluşturulacak.
        public async Task InitializeAsync()
        {
            await SeedRolesAsync();
            await SeedProfessionsAsync();
            await SeedSpeciesAndBreedsAsync();
            await SeedServicesAsync();

            await SeedClinicAsync();
            await AddServicesToAllClinicAsync();

            await SeedVeterinariansAsync();
            await SeedVeterinarianAvailabilitiesAsync();

            await SeedAdminAsync();
        }

        //public enum UserRoleEnum
        //{
        //    Admin = 1,
        //    Veterinarian,
        //    Member,
        //    Manager,
        //    ClinicOwner,
        //    Staff
        //}
        private async Task<bool> SeedRolesAsync()
        {
            var existRoles = await _context.Roles.Select(x=> x.Name).ToListAsync();

            foreach(var role in Enum.GetValues<UserRoleEnum>())
            {
                var role_name = role.ToString();

                if (!existRoles.Contains(role_name))
                {
                    _context.Roles.Add(new Models.Role
                    {
                        Name = role_name,
                        Description = "Temel oluşturulan rollerden birisi",
                        UpdatedAt = DateTime.UtcNow
                    });
                }
            }

            int result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task SeedProfessionsAsync()
        {
            // Mevcut meslekleri getir.
            var existingProfessionNames = (await _context.Professions
                .Select(x => x.Name)
                .ToListAsync())
                .Select(x => x.Trim())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);


            // Eksik meslekleri oluştur.
            var newProfessions = new List<Profession>();

            foreach (var professionName in ProfessionCatalog.Professions)
            {
                string name = professionName.Trim();

                if (!existingProfessionNames.Add(name))
                    continue;

                newProfessions.Add(new Profession
                {
                    Name = name
                });
            }


            // Toplu olarak veritabanına ekle.
            if (newProfessions.Count == 0)
                return;

            _context.Professions.AddRange(newProfessions);

            await _context.SaveChangesAsync();
        }

        public async Task SeedSpeciesAndBreedsAsync()
        {
            var breedMap = AnimalCatalog.BreedsBySpecies;

            var existingSpeciesNames = (await _context.Species
                .Select(x => x.Name)
                .ToListAsync())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var speciesName in breedMap.Keys)
            {
                if (existingSpeciesNames.Add(speciesName))
                {
                    _context.Species.Add(new Species
                    {
                        Name = speciesName
                    });
                }
            }

            await _context.SaveChangesAsync();

            var speciesRecords = await _context.Species
                .AsNoTracking()
                .ToListAsync();

            var speciesIdMap = speciesRecords
                .GroupBy(x => x.Name.Trim(), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    x => x.Key,
                    x => x.First().Id,
                    StringComparer.OrdinalIgnoreCase
                );

            var existingBreeds = await _context.Breeds
                .Select(x => new
                {
                    x.Name,
                    x.SpeciesId
                })
                .ToListAsync();

            var existingBreedKeys = existingBreeds
                .Select(x => $"{x.SpeciesId}:{x.Name.Trim()}")
                .ToHashSet(StringComparer.OrdinalIgnoreCase);


            foreach (var (speciesName, breeds) in breedMap)
            {

                if (!speciesIdMap.TryGetValue(speciesName, out int speciesId))
                {
                    throw new InvalidOperationException(
                        $"Species bulunamadı: {speciesName}"
                    );
                }

                foreach (var breedName in breeds)
                {
                    string breedKey = $"{speciesId}:{breedName.Trim()}";

                    if (!existingBreedKeys.Add(breedKey))
                        continue;

                    _context.Breeds.Add(new Breed
                    {
                        Name = breedName,
                        SpeciesId = speciesId
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

        private async Task SeedServicesAsync()
        {

            var existingNames = await _context.Services
                .Select(x => x.Name)
                .ToListAsync();

            HashSet<string> serviceNames = new(
                existingNames.Select(x => x.Trim()),
                StringComparer.OrdinalIgnoreCase
            );

            foreach (var service in defaultServices)
            {
                if (serviceNames.Add(service.Name))
                {
                    await _context.Services.AddAsync(service);
                }
            }

            if (_context.ChangeTracker.HasChanges())
            {
                await _context.SaveChangesAsync();
            }
        }

        private async Task SeedClinicAsync()
        {
            // ilk varolan kayıtların sadece isimlerini çekiyoruz aynılarını eklememek için.

            var existingClinicNames =  (await _context.Clinics.Select(x=> x.Name).ToListAsync())
                .Select(x=>x.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var (clinicName, clinicData) in ClinicCatalog.Clinics)
            {
                string name = clinicName.Trim();

                // Klinik zaten varsa ekleme.
                if (!existingClinicNames.Add(name))
                    continue;

                Clinic clinic = new Clinic
                {
                    Name = name,
                    Location = clinicData.Location,
                    Description = clinicData.Description,
                    ContactAddress = clinicData.ContactAddress,
                    Telephone = clinicData.Telephone,
                    IsActive = true
                };

                _context.Clinics.Add(clinic);
            }

            await _context.SaveChangesAsync();
        }

        private async Task AddServicesToAllClinicAsync()
        {
            List<int> allServicesIds = await _context.Services.Where(x => x.IsActive).Select(x => x.Id).ToListAsync();
            List<int> allClinicsIds = await _context.Clinics.Select(x=> x.Id).ToListAsync();


            // 3. Mevcut klinik-hizmet ilişkilerini al.
            var existingRelations = (await _context.ClinicServices
                .AsNoTracking()
                .Select(x => new
                {
                    x.ClinicId,
                    x.ServiceId
                })
                .ToListAsync())
                .Select(x => (x.ClinicId, x.ServiceId))
                .ToHashSet();


            // 4. Eksik ilişkileri oluştur.
            var newRelations = new List<ClinicService>();

            foreach (var clinicId in allClinicsIds)
            {
                foreach (var serviceId in allServicesIds)
                {
                    // İlişki zaten varsa atla.
                    if (!existingRelations.Add((clinicId, serviceId)))
                        continue;

                    newRelations.Add(new ClinicService
                    {
                        ClinicId = clinicId,
                        ServiceId = serviceId
                    });
                }
            }


            // 5. Bütün yeni ilişkileri toplu kaydet.
            if (newRelations.Count == 0)
                return;

            _context.ClinicServices.AddRange(newRelations);

            await _context.SaveChangesAsync();
        }


        public async Task SeedVeterinariansAsync()
        {
            var veterinarianSeeds = VeterinarianCatalog.Veterinarians;

            var clinics = await _context.Clinics
                .OrderBy(x => x.Id)
                .ToListAsync();

            if (clinics.Count < veterinarianSeeds.Count)
            {
                throw new InvalidOperationException(
                    "Veteriner seed işlemi için yeterli klinik bulunamadı."
                );
            }

            var veterinarianRole = await _context.Roles
                .FirstOrDefaultAsync(x => x.Name == "Veterinarian");

            if (veterinarianRole == null)
            {
                throw new InvalidOperationException(
                    "Veterinarian rolü bulunamadı."
                );
            }

            var professions = await _context.Professions
                .AsNoTracking()
                .ToListAsync();

            if (professions.Count == 0)
            {
                throw new InvalidOperationException(
                    "Profession kayıtları bulunamadı. Önce Profession seed çalıştırılmalı."
                );
            }

            var serviceIds = await _context.Services
                .Select(x => x.Id)
                .ToListAsync();

            if (serviceIds.Count == 0)
            {
                throw new InvalidOperationException(
                    "Service kayıtları bulunamadı."
                );
            }

            var seedEmails = veterinarianSeeds
                .Select(x => x.Email)
                .ToArray();

            var existingUsers = await _context.Users
                .Where(x => seedEmails.Contains(x.Email))
                .ToListAsync();

            var userMap = existingUsers.ToDictionary(
                x => x.Email.Trim().ToUpperInvariant()
            );


            foreach (var seed in veterinarianSeeds)
            {
                string emailKey = seed.Email.Trim().ToUpperInvariant();

                if (userMap.ContainsKey(emailKey))
                    continue;

                User newUser = new User
                {
                    Name = seed.Name,
                    Surname = seed.Surname,
                    Email = seed.Email,
                    Password = HashUtility.hashPassword(seed.Password),
                    PhoneNumber = seed.PhoneNumber,
                    RoleId = veterinarianRole.Id,
                    IsActivate = true,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Users.Add(newUser);

                userMap.Add(emailKey, newUser);
            }

            await _context.SaveChangesAsync();

            var userIds = userMap.Values
                .Select(x => x.Id)
                .ToList();

            var existingVeterinarians = await _context.Veterinarians
                .Where(x => userIds.Contains(x.UserId))
                .ToDictionaryAsync(x => x.UserId);

            var veterinarians = new List<Veterinarian>();


            for (int i = 0; i < veterinarianSeeds.Count; i++)
            {
                var seed = veterinarianSeeds[i];

                string emailKey = seed.Email.Trim().ToUpperInvariant();

                User user = userMap[emailKey];

                if (user.RoleId != veterinarianRole.Id)
                {
                    throw new InvalidOperationException(
                        $"{seed.Email} hesabı Veterinarian rolüne sahip değil."
                    );
                }

                if (existingVeterinarians.TryGetValue(user.Id, out var existingVet))
                {
                    veterinarians.Add(existingVet);
                    continue;
                }

                var profession = professions[
                    Random.Shared.Next(professions.Count)
                ];

                var clinic = clinics[i];

                Veterinarian newVeterinarian = new Veterinarian
                {
                    UserId = user.Id,

                    FullName = $"{user.Name} {user.Surname}",

                    ProfessionId = profession.Id,

                    ProfessionName = profession.Name,

                    LicenseNumber = seed.LicenseNumber,

                    ClinicId = clinic.Id
                };

                _context.Veterinarians.Add(newVeterinarian);

                veterinarians.Add(newVeterinarian);
            }

            await _context.SaveChangesAsync();

            var veterinarianIds = veterinarians
                .Select(x => x.Id)
                .ToList();

            var existingRelations = (await _context.VeterinarianServices
                .Where(x => veterinarianIds.Contains(x.VeterinarianId))
                .Select(x => new
                {
                    x.VeterinarianId,
                    x.ServiceId
                })
                .ToListAsync())
                .Select(x => (x.VeterinarianId, x.ServiceId))
                .ToHashSet();


            var newRelations = new List<VeterinarianService>();


            foreach (var veterinarian in veterinarians)
            {
                foreach (var serviceId in serviceIds)
                {
                    var relationKey = (
                        veterinarian.Id,
                        serviceId
                    );

                    // Mevcut ilişki varsa atla.
                    if (!existingRelations.Add(relationKey))
                        continue;

                    newRelations.Add(new VeterinarianService
                    {
                        VeterinarianId = veterinarian.Id,
                        ServiceId = serviceId
                    });
                }
            }


            if (newRelations.Count > 0)
            {
                _context.VeterinarianServices.AddRange(newRelations);

                await _context.SaveChangesAsync();
            }
        }


        private async Task SeedVeterinarianAvailabilitiesAsync()
        {
            var veterinarians = await _context.Veterinarians
                .OrderBy(x => x.Id)
                .ToListAsync();

            var veterinariansWithAvailability = await _context.VeterinarianAvailabilities
                .Select(x => x.VeterinarianId)
                .Distinct()
                .ToHashSetAsync();

            var schedules = new List<VeterinarianAvailability>();

            for (int i = 0; i < veterinarians.Count; i++)
            {
                var veterinarian = veterinarians[i];

                // Mevcut çalışma saatlerini değiştirme.
                if (veterinariansWithAvailability.Contains(veterinarian.Id))
                    continue;

                // Veterinerlere sırayla çalışma programı ata.
                var schedule = VeterinarianAvailabilityCatalog.Schedules[
                    i % VeterinarianAvailabilityCatalog.Schedules.Count
                ];

                foreach (var item in schedule)
                {
                    schedules.Add(new VeterinarianAvailability
                    {
                        VeterinarianId = veterinarian.Id,
                        DayOfWeek = item.DayOfWeek,
                        StartTime = item.StartTime,
                        EndTime = item.EndTime,
                        IsActive = true
                    });
                }
            }

            if (schedules.Count == 0)
                return;

            await _context.VeterinarianAvailabilities.AddRangeAsync(schedules);

            await _context.SaveChangesAsync();
        }


        //public class User
        //{
        //    public int Id { get; set; }
        //    public string Name { get; set; } = null!;
        //    public string Surname { get; set; } = null!;
        //    public string Email { get; set; } = null!;
        //    public string Password { get; set; } = null!;
        //    public string? PhoneNumber { get; set; }
        //    public int RoleId { get; set; }
        //    public Role Role { get; set; } = null!;
        //    public bool IsActivate { get; set; }
        //    public DateTime CreatedAt { get; set; }
        //}
        private async Task SeedAdminAsync()
        {
            int Role_Id = await _context.Roles.Where(x => x.Name == UserRoleEnum.Admin.ToString())
                .Select(x => x.Id)
                .FirstOrDefaultAsync();

            if (Role_Id == 0)
                throw new Exception("Admin rolü bulunamadı.");

            bool is_admin_exist = await _context.Users.Where(x => x.Email == "b241210375@sakarya.edu.tr").AnyAsync();

            if (is_admin_exist)
                return;

            _context.Users.Add(new User
            {
                Name = "Emre",
                Surname = "Koca",
                Email = "b241210375@sakarya.edu.tr",
                Password = HashUtility.hashPassword("sau"),
                PhoneNumber = "5412339055",
                RoleId = Role_Id,
                IsActivate = true,
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
        }

    }
}
