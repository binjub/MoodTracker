using SQLite;

namespace MoodTracker.Domain.Entities;

/// <summary>
/// Represents a mood that can be assigned to a journal entry
/// </summary>
[Table("Moods")]
public class Mood
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [NotNull, MaxLength(50)]
    public string Emoji { get; set; } = string.Empty;

    /// <summary>
    /// Category: Positive, Neutral, Negative
    /// </summary>
    [NotNull, MaxLength(20)]
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Display order within category
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Is this a system-defined mood (cannot be deleted)
    /// </summary>
    public bool IsSystem { get; set; } = true;
}

/// <summary>
/// Mood categories enum for type safety
/// </summary>
public static class MoodCategory
{
    public const string Positive = "Positive";
    public const string Neutral = "Neutral";
    public const string Negative = "Negative";
    
    public static readonly string[] All = { Positive, Neutral, Negative };
}

/// <summary>
/// Pre-defined moods with their properties
/// </summary>
public static class PredefinedMoods
{
    public static readonly List<Mood> All = new()
    {
        // Positive moods - using Unicode escape sequences for reliability
        new Mood { Name = "Happy", Emoji = "\U0001F60A", Category = MoodCategory.Positive, DisplayOrder = 1, IsSystem = true },
        new Mood { Name = "Excited", Emoji = "\U0001F929", Category = MoodCategory.Positive, DisplayOrder = 2, IsSystem = true },
        new Mood { Name = "Relaxed", Emoji = "\U0001F60C", Category = MoodCategory.Positive, DisplayOrder = 3, IsSystem = true },
        new Mood { Name = "Grateful", Emoji = "\U0001F64F", Category = MoodCategory.Positive, DisplayOrder = 4, IsSystem = true },
        new Mood { Name = "Confident", Emoji = "\U0001F4AA", Category = MoodCategory.Positive, DisplayOrder = 5, IsSystem = true },
        
        // Neutral moods
        new Mood { Name = "Calm", Emoji = "\U0001F610", Category = MoodCategory.Neutral, DisplayOrder = 1, IsSystem = true },
        new Mood { Name = "Thoughtful", Emoji = "\U0001F914", Category = MoodCategory.Neutral, DisplayOrder = 2, IsSystem = true },
        new Mood { Name = "Curious", Emoji = "\U0001F9D0", Category = MoodCategory.Neutral, DisplayOrder = 3, IsSystem = true },
        new Mood { Name = "Nostalgic", Emoji = "\U0001F60F", Category = MoodCategory.Neutral, DisplayOrder = 4, IsSystem = true },
        new Mood { Name = "Bored", Emoji = "\U0001F971", Category = MoodCategory.Neutral, DisplayOrder = 5, IsSystem = true },
        
        // Negative moods
        new Mood { Name = "Sad", Emoji = "\U0001F622", Category = MoodCategory.Negative, DisplayOrder = 1, IsSystem = true },
        new Mood { Name = "Angry", Emoji = "\U0001F621", Category = MoodCategory.Negative, DisplayOrder = 2, IsSystem = true },
        new Mood { Name = "Stressed", Emoji = "\U0001F62B", Category = MoodCategory.Negative, DisplayOrder = 3, IsSystem = true },
        new Mood { Name = "Lonely", Emoji = "\U0001F614", Category = MoodCategory.Negative, DisplayOrder = 4, IsSystem = true },
        new Mood { Name = "Anxious", Emoji = "\U0001F630", Category = MoodCategory.Negative, DisplayOrder = 5, IsSystem = true }
    };
    
    /// <summary>
    /// Get mood by name
    /// </summary>
    public static Mood? GetByName(string name)
    {
        return All.FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }
    
    /// <summary>
    /// Get moods by category
    /// </summary>
    public static List<Mood> GetByCategory(string category)
    {
        return All.Where(m => m.Category == category).OrderBy(m => m.DisplayOrder).ToList();
    }
    
    /// <summary>
    /// Get category emoji
    /// </summary>
    public static string GetCategoryEmoji(string category) => category switch
    {
        MoodCategory.Positive => "\U0001F60A", // ??
        MoodCategory.Neutral => "\U0001F610",  // ??
        MoodCategory.Negative => "\U0001F614", // ??
        _ => "\U0001F610"
    };
}
