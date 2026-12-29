using System.Diagnostics;
using OfficeIMO;
using OfficeIMO.OpenDocument;

namespace ChallengeTracker;

class Program
{
    static void Main(string[] args)
    {
        Config config = new Config();
        config.TryLoadConfig(AppContext.BaseDirectory + "config.conf");
        
        ChallengeMarkdownGenerator challengeMarkdownGenerator  = new();
        
        OdsChallengeFileInterpreter interpreter = new();
        List<Challenge> interpretedChallenges = interpreter.InterpretFile(config.OdsChallengesFilePath);
        
        string markdown = challengeMarkdownGenerator.GenerateFromTemplateFile(interpretedChallenges, config.MarkdownTemplateFilePath);
        WriteProgressionFile(config.MarkdownFilePath, markdown);
    }

    static void WriteProgressionFile(string pathWithFileNameAndExtension, string content)
    {
        if (!File.Exists(pathWithFileNameAndExtension))
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Progression file not found: {pathWithFileNameAndExtension}");
            Console.WriteLine($"A new one will be created at: {pathWithFileNameAndExtension}");
            Console.ResetColor();
        }
        File.WriteAllText(pathWithFileNameAndExtension, content);
        Console.WriteLine($"Content written to: {pathWithFileNameAndExtension}");
    }
}