using SQLite;

namespace MoodTracker.Domain.Entities;

/// <summary>
/// Represents a tag that can be assigned to journal entries
/// </summary>
[Table("Tags")]
public class Tag
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Category for grouping tags
    /// </summary>
    [MaxLength(50)]
    public string? Category { get; set; }

    /// <summary>
    /// Icon/emoji for the tag
    /// </summary>
    [MaxLength(10)]
    public string? Icon { get; set; }

    /// <summary>
    /// Is this a system-defined tag (pre-built)
    /// </summary>
    public bool IsSystem { get; set; } = false;

    /// <summary>
    /// User who created this tag (null for system tags)
    /// </summary>
    public int? UserId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Tag categories for organization
/// </summary>
public static class TagCategory
{
    public const string Work = "Work & Career";
    public const string Personal = "Personal";
    public const string Health = "Health & Wellness";
    public const string Social = "Social";
    public const string Activities = "Activities";
    public const string Events = "Events";
    public const string Other = "Other";
}

/// <summary>
/// Pre-defined tags as specified in requirements
/// </summary>
public static class PredefinedTags
{
    public static readonly List<Tag> All = new()
    {
        // Work & Career - using Unicode escape sequences
        new Tag { Name = "Work", Category = TagCategory.Work, Icon = "\U0001F4BC", IsSystem = true },       // ??
        new Tag { Name = "Career", Category = TagCategory.Work, Icon = "\U0001F4C8", IsSystem = true },      // ??
        new Tag { Name = "Studies", Category = TagCategory.Work, Icon = "\U0001F4DA", IsSystem = true },     // ??
        new Tag { Name = "Projects", Category = TagCategory.Work, Icon = "\U0001F4DD", IsSystem = true },    // ??
        new Tag { Name = "Planning", Category = TagCategory.Work, Icon = "\U0001F4CB", IsSystem = true },    // ??
        
        // Personal
        new Tag { Name = "Personal Growth", Category = TagCategory.Personal, Icon = "\U0001F331", IsSystem = true }, // ??
        new Tag { Name = "Self-care", Category = TagCategory.Personal, Icon = "\U0001F9D8", IsSystem = true },       // ??
        new Tag { Name = "Reflection", Category = TagCategory.Personal, Icon = "\U0001F4AD", IsSystem = true },      // ??
        new Tag { Name = "Finance", Category = TagCategory.Personal, Icon = "\U0001F4B0", IsSystem = true },         // ??
        new Tag { Name = "Spirituality", Category = TagCategory.Personal, Icon = "\U0001F54A", IsSystem = true },    // ??
        
        // Health & Wellness
        new Tag { Name = "Health", Category = TagCategory.Health, Icon = "\U00002764", IsSystem = true },     // ?
        new Tag { Name = "Fitness", Category = TagCategory.Health, Icon = "\U0001F4AA", IsSystem = true },    // ??
        new Tag { Name = "Exercise", Category = TagCategory.Health, Icon = "\U0001F3C3", IsSystem = true },   // ??
        new Tag { Name = "Meditation", Category = TagCategory.Health, Icon = "\U0001F9D8", IsSystem = true }, // ??
        new Tag { Name = "Yoga", Category = TagCategory.Health, Icon = "\U0001F9D8", IsSystem = true },       // ??
        
        // Social
        new Tag { Name = "Family", Category = TagCategory.Social, Icon = "\U0001F46A", IsSystem = true },         // ??
        new Tag { Name = "Friends", Category = TagCategory.Social, Icon = "\U0001F46B", IsSystem = true },        // ??
        new Tag { Name = "Relationships", Category = TagCategory.Social, Icon = "\U0001F495", IsSystem = true },  // ??
        new Tag { Name = "Parenting", Category = TagCategory.Social, Icon = "\U0001F476", IsSystem = true },      // ??
        
        // Activities
        new Tag { Name = "Hobbies", Category = TagCategory.Activities, Icon = "\U0001F3A8", IsSystem = true },   // ??
        new Tag { Name = "Travel", Category = TagCategory.Activities, Icon = "\U00002708", IsSystem = true },    // ?
        new Tag { Name = "Nature", Category = TagCategory.Activities, Icon = "\U0001F333", IsSystem = true },    // ??
        new Tag { Name = "Reading", Category = TagCategory.Activities, Icon = "\U0001F4D6", IsSystem = true },   // ??
        new Tag { Name = "Writing", Category = TagCategory.Activities, Icon = "\U0000270D", IsSystem = true },   // ?
        new Tag { Name = "Cooking", Category = TagCategory.Activities, Icon = "\U0001F373", IsSystem = true },   // ??
        new Tag { Name = "Music", Category = TagCategory.Activities, Icon = "\U0001F3B5", IsSystem = true },     // ??
        new Tag { Name = "Shopping", Category = TagCategory.Activities, Icon = "\U0001F6D2", IsSystem = true },  // ??
        
        // Events
        new Tag { Name = "Birthday", Category = TagCategory.Events, Icon = "\U0001F382", IsSystem = true },      // ??
        new Tag { Name = "Holiday", Category = TagCategory.Events, Icon = "\U0001F384", IsSystem = true },       // ??
        new Tag { Name = "Vacation", Category = TagCategory.Events, Icon = "\U0001F3D6", IsSystem = true },      // ??
        new Tag { Name = "Celebration", Category = TagCategory.Events, Icon = "\U0001F389", IsSystem = true }    // ??
    };
    
    /// <summary>
    /// Get tag by name
    /// </summary>
    public static Tag? GetByName(string name)
    {
        return All.FirstOrDefault(t => t.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }
    
    /// <summary>
    /// Get default tag icon
    /// </summary>
    public static string DefaultIcon => "\U0001F3F7"; // ??
}
