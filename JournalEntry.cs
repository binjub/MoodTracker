using SQLite;

namespace MoodTracker.Domain.Entities;

[Table("JournalEntries")]
public class JournalEntry
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public int UserId { get; set; }

    /// <summary>
    /// Rich-text/Markdown content of the journal entry
    /// </summary>
    [NotNull]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Primary mood (Required) - stores the mood name
    /// </summary>
    [NotNull, MaxLength(50)]
    public string PrimaryMood { get; set; } = string.Empty;

    /// <summary>
    /// Primary mood category: Positive, Neutral, Negative
    /// </summary>
    [NotNull, MaxLength(20)]
    public string PrimaryMoodCategory { get; set; } = string.Empty;

    /// <summary>
    /// Secondary mood 1 (Optional)
    /// </summary>
    [MaxLength(50)]
    public string? SecondaryMood1 { get; set; }

    /// <summary>
    /// Secondary mood 2 (Optional)
    /// </summary>
    [MaxLength(50)]
    public string? SecondaryMood2 { get; set; }

    /// <summary>
    /// Comma-separated tags for categorization
    /// </summary>
    [MaxLength(1000)]
    public string? Tags { get; set; }

    /// <summary>
    /// Word count of the content
    /// </summary>
    public int WordCount { get; set; }

    /// <summary>
    /// The date this entry is for (only one entry per day allowed)
    /// Stored as date only (time = 00:00:00)
    /// </summary>
    [NotNull]
    public DateTime EntryDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public bool IsDeleted { get; set; } = false;

    // Legacy properties for backward compatibility
    [Obsolete("Use PrimaryMood instead")]
    [MaxLength(200)]
    public string? Title { get; set; }

    [Obsolete("Use PrimaryMood/PrimaryMoodCategory instead")]
    public int MoodLevel { get; set; } = 3;

    [Obsolete("Use PrimaryMood emoji from Mood entity")]
    [MaxLength(50)]
    public string? MoodEmoji { get; set; }

    /// <summary>
    /// Gets all moods as a list (primary + secondary)
    /// </summary>
    [Ignore]
    public List<string> AllMoods
    {
        get
        {
            var moods = new List<string> { PrimaryMood };
            if (!string.IsNullOrEmpty(SecondaryMood1))
                moods.Add(SecondaryMood1);
            if (!string.IsNullOrEmpty(SecondaryMood2))
                moods.Add(SecondaryMood2);
            return moods;
        }
    }

    /// <summary>
    /// Gets tags as a list
    /// </summary>
    [Ignore]
    public List<string> TagList => string.IsNullOrEmpty(Tags) 
        ? new List<string>() 
        : Tags.Split(',', StringSplitOptions.RemoveEmptyEntries)
              .Select(t => t.Trim())
              .Where(t => !string.IsNullOrEmpty(t))
              .ToList();

    /// <summary>
    /// Helper to calculate word count from content
    /// </summary>
    public void CalculateWordCount()
    {
        if (string.IsNullOrWhiteSpace(Content))
        {
            WordCount = 0;
            return;
        }

        // Remove HTML tags if any
        var plainText = System.Text.RegularExpressions.Regex.Replace(Content, "<[^>]+>", " ");
        // Split by whitespace and count non-empty words
        WordCount = plainText.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
    }
}
