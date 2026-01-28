using MoodTracker.Config;
using MoodTracker.Domain.Entities;
using MoodTracker.Domain.Repositories;

namespace MoodTracker.Infrastructure.Repositories;

public class JournalRepository : IJournalRepository
{
    private readonly DatabaseConfig _databaseConfig;

    public JournalRepository(DatabaseConfig databaseConfig)
    {
        _databaseConfig = databaseConfig;
    }

    public async Task<List<JournalEntry>> GetAllByUserIdAsync(int userId)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            return await connection.Table<JournalEntry>()
                .Where(j => j.UserId == userId && !j.IsDeleted)
                .OrderByDescending(j => j.EntryDate)
                .ToListAsync();
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<JournalEntry?> GetByIdAsync(int id)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            return await connection.Table<JournalEntry>()
                .FirstOrDefaultAsync(j => j.Id == id && !j.IsDeleted);
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<JournalEntry?> GetByDateAsync(int userId, DateTime date)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            var entryDate = date.Date;
            return await connection.Table<JournalEntry>()
                .FirstOrDefaultAsync(j => j.UserId == userId && !j.IsDeleted && j.EntryDate == entryDate);
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<bool> EntryExistsForDateAsync(int userId, DateTime date)
    {
        var entry = await GetByDateAsync(userId, date);
        return entry != null;
    }

    public async Task<List<JournalEntry>> GetByDateRangeAsync(int userId, DateTime startDate, DateTime endDate)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            var start = startDate.Date;
            var end = endDate.Date.AddDays(1).AddTicks(-1); // End of day
            
            return await connection.Table<JournalEntry>()
                .Where(j => j.UserId == userId && !j.IsDeleted 
                    && j.EntryDate >= start && j.EntryDate <= end)
                .OrderByDescending(j => j.EntryDate)
                .ToListAsync();
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<List<JournalEntry>> GetByMoodAsync(int userId, string moodName)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            var entries = await connection.Table<JournalEntry>()
                .Where(j => j.UserId == userId && !j.IsDeleted)
                .ToListAsync();

            // Filter for primary or secondary moods
            return entries
                .Where(j => j.PrimaryMood.Equals(moodName, StringComparison.OrdinalIgnoreCase) ||
                           (j.SecondaryMood1 != null && j.SecondaryMood1.Equals(moodName, StringComparison.OrdinalIgnoreCase)) ||
                           (j.SecondaryMood2 != null && j.SecondaryMood2.Equals(moodName, StringComparison.OrdinalIgnoreCase)))
                .OrderByDescending(j => j.EntryDate)
                .ToList();
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<List<JournalEntry>> GetByMoodCategoryAsync(int userId, string category)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            return await connection.Table<JournalEntry>()
                .Where(j => j.UserId == userId && !j.IsDeleted && j.PrimaryMoodCategory == category)
                .OrderByDescending(j => j.EntryDate)
                .ToListAsync();
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<List<JournalEntry>> GetByTagAsync(int userId, string tag)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            var entries = await connection.Table<JournalEntry>()
                .Where(j => j.UserId == userId && !j.IsDeleted)
                .ToListAsync();

            var lowerTag = tag.ToLower();
            return entries
                .Where(j => j.Tags != null && j.TagList.Any(t => t.ToLower() == lowerTag))
                .OrderByDescending(j => j.EntryDate)
                .ToList();
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<List<JournalEntry>> SearchAsync(int userId, string searchTerm)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            var lowerSearchTerm = searchTerm.ToLower();
            var entries = await connection.Table<JournalEntry>()
                .Where(j => j.UserId == userId && !j.IsDeleted)
                .ToListAsync();

            return entries
                .Where(j => j.Content.ToLower().Contains(lowerSearchTerm) ||
                           j.PrimaryMood.ToLower().Contains(lowerSearchTerm) ||
                           (j.Tags != null && j.Tags.ToLower().Contains(lowerSearchTerm)))
                .OrderByDescending(j => j.EntryDate)
                .ToList();
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<List<JournalEntry>> SearchAdvancedAsync(
        int userId, 
        string? searchTerm = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        List<string>? moods = null,
        List<string>? tags = null)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            var entries = await connection.Table<JournalEntry>()
                .Where(j => j.UserId == userId && !j.IsDeleted)
                .ToListAsync();

            var filtered = entries.AsEnumerable();

            // Date range filter
            if (startDate.HasValue)
            {
                filtered = filtered.Where(j => j.EntryDate >= startDate.Value.Date);
            }
            if (endDate.HasValue)
            {
                filtered = filtered.Where(j => j.EntryDate <= endDate.Value.Date);
            }

            // Search term filter
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.ToLower();
                filtered = filtered.Where(j => 
                    j.Content.ToLower().Contains(term) ||
                    j.PrimaryMood.ToLower().Contains(term) ||
                    (j.Tags != null && j.Tags.ToLower().Contains(term)));
            }

            // Mood filter
            if (moods != null && moods.Any())
            {
                var lowerMoods = moods.Select(m => m.ToLower()).ToList();
                filtered = filtered.Where(j => 
                    lowerMoods.Contains(j.PrimaryMood.ToLower()) ||
                    (j.SecondaryMood1 != null && lowerMoods.Contains(j.SecondaryMood1.ToLower())) ||
                    (j.SecondaryMood2 != null && lowerMoods.Contains(j.SecondaryMood2.ToLower())));
            }

            // Tag filter
            if (tags != null && tags.Any())
            {
                var lowerTags = tags.Select(t => t.ToLower()).ToList();
                filtered = filtered.Where(j => 
                    j.Tags != null && j.TagList.Any(t => lowerTags.Contains(t.ToLower())));
            }

            return filtered.OrderByDescending(j => j.EntryDate).ToList();
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<int> CreateAsync(JournalEntry entry)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            entry.CreatedAt = DateTime.UtcNow;
            entry.EntryDate = entry.EntryDate.Date; // Ensure only date, no time
            entry.CalculateWordCount();
            return await connection.InsertAsync(entry);
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<int> UpdateAsync(JournalEntry entry)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            entry.UpdatedAt = DateTime.UtcNow;
            entry.CalculateWordCount();
            return await connection.UpdateAsync(entry);
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<int> SoftDeleteAsync(int id)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            var entry = await connection.Table<JournalEntry>()
                .FirstOrDefaultAsync(j => j.Id == id);
            
            if (entry != null)
            {
                entry.IsDeleted = true;
                entry.UpdatedAt = DateTime.UtcNow;
                return await connection.UpdateAsync(entry);
            }
            return 0;
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<int> DeleteAsync(int id)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            return await connection.DeleteAsync<JournalEntry>(id);
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<int> GetCountByUserIdAsync(int userId)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            return await connection.Table<JournalEntry>()
                .CountAsync(j => j.UserId == userId && !j.IsDeleted);
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<List<DateTime>> GetAllEntryDatesAsync(int userId)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            var entries = await connection.Table<JournalEntry>()
                .Where(j => j.UserId == userId && !j.IsDeleted)
                .ToListAsync();

            return entries.Select(j => j.EntryDate.Date).Distinct().OrderBy(d => d).ToList();
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<List<JournalEntry>> GetEntriesForAnalyticsAsync(int userId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            var query = connection.Table<JournalEntry>()
                .Where(j => j.UserId == userId && !j.IsDeleted);

            var entries = await query.ToListAsync();

            if (startDate.HasValue)
            {
                entries = entries.Where(j => j.EntryDate >= startDate.Value.Date).ToList();
            }
            if (endDate.HasValue)
            {
                entries = entries.Where(j => j.EntryDate <= endDate.Value.Date).ToList();
            }

            return entries.OrderBy(j => j.EntryDate).ToList();
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    [Obsolete("Use GetByMoodAsync instead")]
    public async Task<List<JournalEntry>> GetByMoodLevelAsync(int userId, int moodLevel)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            return await connection.Table<JournalEntry>()
                .Where(j => j.UserId == userId && !j.IsDeleted && j.MoodLevel == moodLevel)
                .OrderByDescending(j => j.EntryDate)
                .ToListAsync();
        }
        finally
        {
            await connection.CloseAsync();
        }
    }
}
