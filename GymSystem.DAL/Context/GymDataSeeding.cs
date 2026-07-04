

using GymSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace GymSystem.DAL.Context
{
    // static => helper , utility classes
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext dbContext, string seedFolderPath, ILogger logger)
        {
            try
            {
                // get data from json file
                // check if plans have data 
                if (!await dbContext.Plans.AnyAsync())
                {
                    // seed from json
                    // generic method

                    var plans = LoadDataFromJsonFile<Plan>(seedFolderPath, "plans.json");
                    if (plans.Any())
                    {
                        dbContext.Plans.AddRange(plans);
                        logger.LogInformation($"Plans Seeded With Count = {plans.Count}");
                    }

                    // save changes
                    if (dbContext.ChangeTracker.HasChanges())
                        await dbContext.SaveChangesAsync();
                    else
                        logger.LogInformation("Plan Already Seeded");
                }
            }
            catch (Exception ex)
            {
                logger.LogInformation(ex, "Seeding Failed");
                throw;
            }
        }

        public static List<T> LoadDataFromJsonFile<T>(string folderPath, string fileName)
        {
            // file path

            var filePath = Path.Combine(folderPath, fileName);
            if (!File.Exists(filePath))
                throw new FileNotFoundException("File Data Not Found");
            //read data from json file
            var data = File.ReadAllText(filePath);

            // options ignor case sensitive
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };

            // json => list
            return JsonSerializer.Deserialize<List<T>>(data, options) ?? [];
        }
    }
}
