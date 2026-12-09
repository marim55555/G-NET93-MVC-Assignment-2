using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GymManagementSystem.DataSeeding
{
    public static class GymDataSeeding
    {
        //                           plans.json               c:..Gym
        private async static Task<List<T>> Load<T>(string filename, string FolderPath)
        {
            // c:..Gym\plans.json
            var filepath = Path.Combine(FolderPath, filename);
            if (!File.Exists(filepath))
            {
                throw new FileNotFoundException($"File {filename} not found in {FolderPath}");
            }

            var Data = await File.ReadAllTextAsync(filepath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true

            };
            options.Converters.Add(new JsonStringEnumConverter());


            return JsonSerializer.Deserialize<List<T>>(Data, options) ?? [];
        }

        public static async Task SeedAsync(GymDBcontext dBcontext, ILogger logger, string seedFolderPath, CancellationToken ct)
        {
            try
            {
                if (!await dBcontext.Plans.AnyAsync(ct))
                {
                    var plans = await Load<Plan>("plans.json", seedFolderPath);
                    if (plans.Count() > 0)
                    {
                        await dBcontext.Plans.AddRangeAsync(plans);
                        logger.LogInformation($"Seeded {plans.Count()} plans into ram");
                    }
                }
                if (dBcontext.ChangeTracker.HasChanges())
                {
                    await dBcontext.SaveChangesAsync(ct);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding the database");
                throw;
            }

        }
    }
}
