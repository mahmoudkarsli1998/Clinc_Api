using Clinc_Api.Contexts;
using Clinc_Api.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Clinc_Api.DataSeeding
{
    public static class ClinicDataSeeder
    {
        public static async Task SeedAsync(ClinicDbContext dbContext , string filesPath , ILogger logger , CancellationToken ct = default)
        {
            if (await dbContext.Clinics.AnyAsync(ct))
            {
                logger.LogInformation("Clinics table already has data. Skipping seed.");
                return;
            }

            var clinics = LoadFromJson<Clinic>(filesPath, "clinics.json");
            logger.LogInformation("Loaded {Count} clinics from clinics.json.", clinics.Count);

            dbContext.Clinics.AddRange(clinics);
            var saved = await dbContext.SaveChangesAsync(ct);
            logger.LogInformation("Seeded clinics. Rows saved: {Saved}.", saved);
        }

        private static List<T> LoadFromJson<T>(string folder, string fileName)
        {
            var filePath = Path.Combine(folder, fileName);
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"File not found: {filePath}");
            }

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            var jsonData = File.ReadAllText(filePath);
            options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<T>>(jsonData, options) ?? new List<T>();
        }
    }
}
