using System.Text;

namespace ChallengeTracker;

public class ChallengeMarkdownGenerator
{
    private const string ChallengesTableTemplate = "{challenges.table}";
    public const string StatisticsTemplateTemplate = "{stats.table}";
    /// <summary>
    /// Use these keywords in the template file
    /// {challenges.table} to show challenges table
    /// {stats.table} to show statistics
    /// </summary>
    /// <param name="inputTemplate"></param>
    /// <returns></returns>
    public string GenerateFromTemplate(IReadOnlyList<Challenge> challenges, string inputTemplate)
    {
        return ReplacePlaceholders(challenges, inputTemplate);
    }

    string ReplacePlaceholders(IReadOnlyList<Challenge> challenges, string textWithPlaceholders)
    {
        return textWithPlaceholders
            .Replace(ChallengesTableTemplate, BuildChallengeTable(challenges))
            .Replace(StatisticsTemplateTemplate, BuildStatistics(challenges));
    }
    public string GenerateFromTemplateFile(IReadOnlyList<Challenge> challenges, string textFilePath)
    {
        bool canReadTemplateFile = TryReadTemplateFile(textFilePath, out string template);
        if (!canReadTemplateFile)
        {
            Console.WriteLine("Couldn't read template.");
            return "";
        }
        return ReplacePlaceholders(challenges, template);
    }
    bool TryReadTemplateFile(string path, out string content)
    {
        if (!File.Exists(path))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Template file not found: {path}");
            Console.ResetColor();
            content = string.Empty;
            return false;
        }
        
        content = File.ReadAllText(path);
        return true;
    }
    string BuildChallengeTable(IReadOnlyList<Challenge> challenges)
    {
        StringBuilder builder = new();

        builder.AppendLine("| ID | Name | Languages | Category | Status |");
        builder.AppendLine("| --- | --- | --- | --- | --- |");

        foreach (Challenge challenge in challenges)
        {
            string challengeNameLink = string.IsNullOrEmpty(challenge.SourceCodePath) ? challenge.Name : $"[{challenge.Name}]({challenge.SourceCodePath})";
            builder.AppendLine(
                $"| {challenge.Id.ToString("D3")} | {challengeNameLink} | {challenge.ProgrammingLanguages} | {challenge.Category} | {challenge.CurrentProgressionStatus} |");
        }
        return builder.ToString();
    }

    string BuildStatistics(IReadOnlyList<Challenge> challenges)
    {
        StringBuilder builder = new();
        
        int completedChallenges = challenges.Count(c => c.CurrentProgressionStatus == ProgressionStatus.Completed);
        int notStartedChallenges = challenges.Count(c => c.CurrentProgressionStatus == ProgressionStatus.NotStarted);
        int pausedChallenges = challenges.Count(c => c.CurrentProgressionStatus == ProgressionStatus.Paused);
        int abandonedChallenges = challenges.Count(c => c.CurrentProgressionStatus == ProgressionStatus.Abandoned);
        int inProgressChallenges = challenges.Count(c => c.CurrentProgressionStatus == ProgressionStatus.InProgress);

        builder.AppendLine("- **Completed**: " + completedChallenges);
        builder.AppendLine("- **In Progress**: " + inProgressChallenges);
        builder.AppendLine("- **Not Started**: " + notStartedChallenges);
        builder.AppendLine("- **Paused**: " + pausedChallenges);
        builder.AppendLine("- **Abandoned**: " + abandonedChallenges);
        
        return builder.ToString();
    }
}
