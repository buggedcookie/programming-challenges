namespace ChallengeTracker;

public record Challenge(int Id, string Name, string ProgrammingLanguages, string Category, string SourceCodePath, ProgressionStatus CurrentProgressionStatus);