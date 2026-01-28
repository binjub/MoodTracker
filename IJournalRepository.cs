using MoodTracker.Domain.Entities;

namespace MoodTracker.Domain.Repositories;

public interface IJournalRepository
{
    /// <summary>
    /// Gets all journal entries for a specific user
    /// </summary>
    Task<List<JournalEntry>> GetAllByUserIdAsync(int userId);

    /// <summary>
    /// Gets a journal entry by its ID
    /// </summary>
    Task<JournalEntry?> GetByIdAsync(int id);

    /// <summary>
    /// Gets the journal entry for a specific date (one entry per day)
    /// </summary>
    Task<JournalEntry?> GetByDateAsync(int userId, DateTime date);

    /// <summary>
    /// Checks if an entry exists for a specific date
    /// </summary>
    Task<bool> EntryExistsForDateAsync(int userId, DateTime date);

    /// <summary>
    /// Gets journal entries for a user within a date range
    /// </summary>
    Task<List<JournalEntry>> GetByDateRangeAsync(int userId, DateTime startDate, DateTime endDate);

    /// <summary>
    /// Gets journal entries by mood
    /// </summary>
    Task<List<JournalEntry>> GetByMoodAsync(int userId, string moodName);

    /// <summary>
    /// Gets journal entries by mood category
    /// </summary>
    Task<List<JournalEntry>> GetByMoodCategoryAsync(int userId, string category);

    /// <summary>
    /// Gets journal entries by tag
    /// </summary>
    Task<List<JournalEntry>> GetByTagAsync(int userId, string tag);

    /// <summary>
    /// Searches journal entries by content
    /// </summary>
    Task<List<JournalEntry>> SearchAsync(int userId, string searchTerm);

    /// <summary>
    /// Advanced search with multiple filters
    /// </summary>
    Task<List<JournalEntry>> SearchAdvancedAsync(
        int userId, 
        string? searchTerm = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        List<string>? moods = null,
        List<string>? tags = null);

    /// <summary>
    /// Creates a new journal entry
    /// </summary>
    Task<int> CreateAsync(JournalEntry entry);

    /// <summary>
    /// Updates an existing journal entry
    /// </summary>
    Task<int> UpdateAsync(JournalEntry entry);

    /// <summary>
    /// Soft deletes a journal entry (sets IsDeleted flag)
    /// </summary>
    Task<int> SoftDeleteAsync(int id);

    /// <summary>
    /// Permanently deletes a journal entry
    /// </summary>
    Task<int> DeleteAsync(int id);

    /// <summary>
    /// Gets the count of journal entries for a user
    /// </summary>
    Task<int> GetCountByUserIdAsync(int userId);

    /// <summary>
    /// Gets all entry dates for streak calculation
    /// </summary>
    Task<List<DateTime>> GetAllEntryDatesAsync(int userId);

    /// <summary>
    /// Gets all entries for analytics (within optional date range)
    /// </summary>
    Task<List<JournalEntry>> GetEntriesForAnalyticsAsync(int userId, DateTime? startDate = null, DateTime? endDate = null);

    // Legacy method for backward compatibility
    [Obsolete("Use GetByMoodAsync instead")]
    Task<List<JournalEntry>> GetByMoodLevelAsync(int userId, int moodLevel);
}
