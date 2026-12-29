namespace ChallengeTracker;

public class Config
{
    public string OdsChallengesFilePath { get; set; }
    public string MarkdownTemplateFilePath { get; set; }
    public string MarkdownFilePath { get; set; }

    private string config;

    public bool TryLoadConfig(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine($"Config file {filePath} not found");
            return false;
        }
        config = File.ReadAllText(filePath);
        InterpretConfig(config);
        return string.IsNullOrEmpty(config);
    }
    void InterpretConfig(string input)
    {
        input = input.Replace(" ", "");

        var groups = input.Split("\n");
        foreach (var group in groups)
        {
            var kp = group.Split("=");
            switch (kp[0].ToLower())
            {
                case "odschallengesfilepath":
                    OdsChallengesFilePath = kp[1];
                    Console.WriteLine($"OdsChallengesFilePath is now set to {OdsChallengesFilePath}");
                    break;
                case "markdowntemplatefilepath":
                    MarkdownTemplateFilePath = kp[1];
                    Console.WriteLine($"MarkdownTemplateFilePath is now set to {MarkdownTemplateFilePath}");
                    break;
                case "markdownfilepath":
                    MarkdownFilePath = kp[1];
                    Console.WriteLine($"MarkdownFilePath is now set to {MarkdownFilePath}");
                    break;
                default:
                    //Console.WriteLine($"Unknown key: {kp[0]}, and value: {kp[1]}");
                    break;
            }
        }
    }
}