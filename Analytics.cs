namespace MoodTracker.Domain.Entities;

/// <summary>
/// Analytics data models for dashboard and reporting
/// </summary>

/// <summary>
/// Mood distribution data for charts
/// </summary>
public class MoodDistribution
{
    public string Category { get; set; } = string.Empty;
    public int Count { get; set; }
    public double Percentage { get; set; }
    public string Color { get; set; } = string.Empty;
}

/// <summary>
/// Individual mood frequency
/// </summary>
public class MoodFrequency
{
    public string MoodName { get; set; } = string.Empty;
    public string Emoji { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int Count { get; set; }
    public double Percentage { get; set; }
}

/// <summary>
/// Tag usage statistics
/// </summary>
public class TagUsage
{
    public string TagName { get; set; } = string.Empty;
    public string? Icon { get; set; }
    public string? Category { get; set; }
    public int Count { get; set; }
    public double Percentage { get; set; }
}

/// <summary>
/// Streak information
/// </summary>
public class StreakInfo
{
    public int CurrentStreak { get; set; }
    public int LongestStreak { get; set; }
    public DateTime? CurrentStreakStartDate { get; set; }
    public DateTime? LongestStreakStartDate { get; set; }
    public DateTime? LongestStreakEndDate { get; set; }
    public List<DateTime> MissedDays { get; set; } = new();
}

/// <summary>
/// Word count trend data
/// </summary>
public class WordCountTrend
{
    public DateTime Date { get; set; }
    public int WordCount { get; set; }
}

/// <summary>
/// Complete analytics summary
/// </summary>
public class AnalyticsSummary
{
    public int TotalEntries { get; set; }
    public int TotalWords { get; set; }
    public double AverageWordsPerEntry { get; set; }
    
    // Mood Analytics
    public List<MoodDistribution> MoodDistribution { get; set; } = new();
    public MoodFrequency? MostFrequentMood { get; set; }
    public List<MoodFrequency> AllMoodFrequencies { get; set; } = new();
    
    // Streak Analytics
    public StreakInfo StreakInfo { get; set; } = new();
    
    // Tag Analytics
    public List<TagUsage> MostUsedTags { get; set; } = new();
    public Dictionary<string, double> TagCategoryBreakdown { get; set; } = new();
    
    // Word Count Trends
    public List<WordCountTrend> WordCountTrends { get; set; } = new();
    
    // Date Range
    public DateTime? FirstEntryDate { get; set; }
    public DateTime? LastEntryDate { get; set; }
}
