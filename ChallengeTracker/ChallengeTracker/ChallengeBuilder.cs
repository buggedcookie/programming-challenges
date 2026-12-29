namespace ChallengeTracker;

public class ChallengeBuilder
{
    int Id { get; set; }
    string Name { get; set; }
    string Languages { get; set; }
    string Category { get; set; }
    string Source { get; set; }
    ProgressionStatus Status { get; set; }
    public ChallengeBuilder WithId(int id)
    {
        Id = id;
        return this;
    }
    public ChallengeBuilder WithName(string name)
    {
        Name = name;
        return this;
    }

    public ChallengeBuilder WithLanguages(string languages)
    {
        Languages = languages;
        return this;
    }

    public ChallengeBuilder WithCategory(string category)
    {
        Category = category;
        return this;
    }

    public ChallengeBuilder WithSource(string source)
    {
        Source = source;
        return this;
    }

    public ChallengeBuilder WithStatus(ProgressionStatus status)
    {
        Status = status;
        return this;
    }

    public void Clear()
    {
        Id = -1;
        Name = string.Empty;
        Languages = string.Empty;
        Category = string.Empty;
        Source = string.Empty;
        Status = ProgressionStatus.NotStarted;
    }
    public Challenge Build()
    {
        return new Challenge(Id, Name, Languages, Category, Source, Status);
    }
}