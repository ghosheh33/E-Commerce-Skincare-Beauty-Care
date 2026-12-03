using E_Commerce_Skincare_Beauty_Care.Models;

public interface ISiteSettingsService
{
    Task<SiteSettings> GetSettingsAsync();
    Task UpdateSettingsAsync(SiteSettings settings);
}