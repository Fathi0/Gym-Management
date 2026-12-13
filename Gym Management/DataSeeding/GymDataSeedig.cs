using Gym_Management.Contexts;
using Gym_Management.Entites;
using System.Text.Json;

namespace Gym_Management.DataSeeding
{
    public static class GymDataSeedig
    {
        public static async Task SeedAsync(GymDbContext dbContext,string seedPath,CancellationToken ct = default)
        {
            try
            {
                if (!dbContext.Plans.Any())
                {
                    var plans = LoadDataFromJsonFile<Plan>("Plans.json", seedPath);
                    dbContext.Plans.AddRange(plans);
                    await dbContext.SaveChangesAsync(ct);
                }
            }catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        private static IEnumerable<T> LoadDataFromJsonFile<T>(string fileName,string folderPath)
        {
            var filePath = Path.Combine(folderPath, fileName);
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Seed File Not Found: {filePath}");
            }
           var JsonData =  File.ReadAllText(filePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<IEnumerable<T>>(JsonData) ?? [];
        }
    }
}
