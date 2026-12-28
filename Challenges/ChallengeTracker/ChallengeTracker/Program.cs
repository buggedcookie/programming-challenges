using System.Diagnostics;
using System.Text;
using OfficeIMO;

namespace ChallengeTracker;
using OfficeIMO.OpenDocument;

public class Config
{
    public string OdsChallengesFilePath { get; set; } = AppContext.BaseDirectory + "Challenges.ods";
    public string MarkdownTemplateFilePath { get; set; } = AppContext.BaseDirectory + "progress.md.template";
    public string MarkdownFilePath { get; set; } = AppContext.BaseDirectory + "progress.md";

    public void LoadConfig(string input)
    {
        input = input.Replace(" ", "");

        var groups = input.Split("\n");
        
        foreach (var group in groups)
        {
            var kp = group.Split("=");
            switch (kp[0].ToLower())
            {
                case "odschallengesfilepath":
                    OdsChallengesFilePath = AppContext.BaseDirectory + kp[1];
                    Console.WriteLine($"OdsChallengesFilePath is now set to {OdsChallengesFilePath}");
                    break;
                case "markdowntemplatefilepath":
                    MarkdownTemplateFilePath = AppContext.BaseDirectory + kp[1];
                    Console.WriteLine($"MarkdownTemplateFilePath is now set to {MarkdownTemplateFilePath}");
                    break;
                case "markdownfilepath":
                    MarkdownFilePath = AppContext.BaseDirectory + kp[1];
                    Console.WriteLine($"MarkdownFilePath is now set to {MarkdownFilePath}");
                    break;
                default:
                    break;
            }
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Config config  = new Config();
        config.LoadConfig(File.ReadAllText(AppContext.BaseDirectory + "./config.conf"));
        
        List<ChallengeElement> challengeElements = new();
        ChallengeElementBuilder elementBuilder = new ChallengeElementBuilder();
        ReadOpenDocumentAndBuildChallengeElements(challengeElements, elementBuilder, config.OdsChallengesFilePath);
        string markdown = BuildMarkdownDocument(challengeElements, elementBuilder, config.MarkdownTemplateFilePath);
        Console.WriteLine(markdown);
        SaveToMarkdownDocument(markdown, config.MarkdownFilePath);
        elementBuilder.Clear();
    }

    public static void SaveToMarkdownDocument(string markdown, string filePathWithoutExtension)
    {
        File.WriteAllText(filePathWithoutExtension + ".md", markdown);
        Console.WriteLine("Done!");
    }
    public static void ReadOpenDocumentAndBuildChallengeElements(List<ChallengeElement> challengeElements,
        ChallengeElementBuilder elementBuilder,  string odsFilePath)
    {
        using (OdsDocument workbook = OdsDocument.Load(odsFilePath)) {
            foreach (OdsSheet sheet in workbook.Sheets) {
                if (sheet.UsedRange is not OdsUsedRange used) continue;
                for (long row = used.FirstRow; row <= used.LastRow; row++) {
                    var cells = new List<string>();
                    for (long column = used.FirstColumn; column <= used.LastColumn; column++) {
                        if (row == 0)
                        {
                            elementBuilder.Clear();
                            elementBuilder.WithId(-69);
                            continue;
                        }
                        cells.Add(sheet.Cell(row, column).Text);
                        var cellText = sheet.Cell(row, column).Text;
                        if (string.IsNullOrEmpty(cellText)) return;
                            switch(sheet.Cell(0, column).Text.ToLower())
                            {
                                case "id":
                                    elementBuilder.WithId(int.TryParse(cellText, out var n) ? n : -1); // Shouldn't happen but if it does well idk idc
                                    elementBuilder.SetIdColumnIndex((int)column);
                                    break;
                                case "name":
                                    elementBuilder.WithName(cellText);
                                    elementBuilder.SetNameColumnIndex((int)column);
                                    break;
                                case "languages":
                                    elementBuilder.WithLanguages(cellText);
                                    elementBuilder.SetLanguagesColumnIndex((int)column);
                                    break;
                                case "category":
                                    elementBuilder.WithCategory(cellText);
                                    elementBuilder.SetCategoryColumnIndex((int)column);
                                    break;
                                case "source":
                                    elementBuilder.WithSource(cellText);
                                    elementBuilder.SetSourceColumnIndex((int)column);
                                    break;
                                case "status":
                                    elementBuilder.WithStatus(cellText);
                                    elementBuilder.SetStatusColumnIndex((int)column);
                                        break;
                                default:
                                    Console.WriteLine(
                                        "Yeah this shouldn't happen, please update the program code if new columns have been added");
                                    break;
                            };
                    }
                    //Console.WriteLine($"{sheet.Name}: {string.Join(" | ", cells)}");
                    
                    if(row > 0)
                        challengeElements.Add(elementBuilder.Build());
                    elementBuilder.Clear();
                }

                foreach (var element in challengeElements)
                {
                    if(String.IsNullOrEmpty(element.Name) && String.IsNullOrEmpty(element.Status)) continue;
                    if(element.Id < 0) continue; // Just ignoring errors here because yes.
                    Console.WriteLine(element);
                }
            }
        }
    }

    public static string BuildMarkdownDocument(List<ChallengeElement> challengeElements, ChallengeElementBuilder elementBuilder, string markdownTemplateFilePath)
    {
        string markdown = "error";
        OrderedDictionary<int, string> columnsOrder = new()
        {
            { elementBuilder.IdColumnIndex, "id" },
            { elementBuilder.NameColumnIndex, "name" },
            { elementBuilder.LanguageColumnIndex, "language" },
            { elementBuilder.CategoryColumnIndex, "category" },
            { elementBuilder.SourceColumnIndex, "source" },
            { elementBuilder.StatusColumnIndex, "status" },

        };
        
        columnsOrder = new OrderedDictionary<int, string>(columnsOrder.OrderBy(x => x.Key));

        StringBuilder challengesStringBuilder = new();

        challengesStringBuilder.Append("|");
        foreach (var column in columnsOrder)
        {
            challengesStringBuilder.Append(column.Value + "|");
        }
        challengesStringBuilder.Append("\n|");
        foreach (var column in columnsOrder)
        {
            challengesStringBuilder.Append("---|");
        }

        foreach (var element in challengeElements)
        {
            challengesStringBuilder.Append($"\n|{element.Id}|{element.Name}|{element.Languages}|{element.Category}|{element.Source}|{element.Status}|");
        }
        //Console.WriteLine(challengesStringBuilder);
        try
        {
            using StreamReader reader = new(markdownTemplateFilePath);

            string text = reader.ReadToEnd();
            text = text.Replace("{progress.table}", challengesStringBuilder.ToString());
            string stats =
                $"- **Total challenges:** `{challengeElements.Count}`\n" +
                $"- **Completed:** `{challengeElements.Count(c => c.Status.ToLower() == "completed")}`\n" +
                $"- **In progress:** `{challengeElements.Count(c => c.Status.ToLower() == "in progress")}`\n" +
                $"- **Not started:** `{challengeElements.Count(c => c.Status.ToLower() == "not started")}`\n" +
                $"- **Paused:** `{challengeElements.Count(c => c.Status.ToLower() == "paused")}`\n";
            text = text.Replace("{stats.table}", stats);
            markdown = text;
        }
        catch (IOException e)
        {
            Console.WriteLine("The file could not be read:");
            Console.WriteLine(e.Message);
        }
        return markdown;
    }
    
    
}

public class ChallengeElement
{
    public ChallengeElement(int id, string name, string languages, string category, string source, string status)
    {
        Id = id;
        Name = name;
        Languages = languages;
        Category = category;
        Source = source;
        Status = status;
    }

    public int Id { get; set; }
    public string Name { get; set; }
    public string Languages { get; set; }
    public string Category { get; set; }
    public string Source { get; set; }
    public string Status { get; set; }
    
    public override string ToString()
    {
        return $"Id: {Id}  | Name: {Name} | Languages: {Languages} | Category: {Category} | Source: {Source} | Status: {Status}";
    }
}

public class ChallengeElementBuilder
{
    int Id { get; set; }
    public int IdColumnIndex { get; set; }
    
    string Name { get; set; }
    public int NameColumnIndex { get; set; }
    
    string Languages { get; set; }
    public int LanguageColumnIndex { get; set; }
    
    string Category { get; set; }
    public int  CategoryColumnIndex { get; set; }
    
    string Source { get; set; }
    public  int  SourceColumnIndex { get; set; }
    
    string Status { get; set; }
    public int  StatusColumnIndex { get; set; }
    public ChallengeElementBuilder WithId(int id)
    {
        Id = id;
        return this;
    }

    public ChallengeElementBuilder SetIdColumnIndex(int index)
    {
        IdColumnIndex = index;
        return this;
    }

    public ChallengeElementBuilder SetNameColumnIndex(int index)
    {
        NameColumnIndex = index;
        return this;
    }

    public ChallengeElementBuilder SetLanguagesColumnIndex(int index)
    {
        LanguageColumnIndex = index;
        return this;
    }

    public ChallengeElementBuilder SetCategoryColumnIndex(int index)
    {
        CategoryColumnIndex = index;
        return this;
    }

    public ChallengeElementBuilder SetSourceColumnIndex(int index)
    {
        SourceColumnIndex = index;
        return this;
    }

    public ChallengeElementBuilder SetStatusColumnIndex(int index)
    {
        StatusColumnIndex = index;
        return this;
    }
    

    public ChallengeElementBuilder WithName(string name)
    {
        Name = name;
        return this;
    }

    public ChallengeElementBuilder WithLanguages(string languages)
    {
        Languages = languages;
        return this;
    }

    public ChallengeElementBuilder WithCategory(string category)
    {
        Category = category;
        return this;
    }

    public ChallengeElementBuilder WithSource(string source)
    {
        Source = source;
        return this;
    }

    public ChallengeElementBuilder WithStatus(string status)
    {
        Status = status;
        return this;
    }

    public ChallengeElementBuilder Clear()
    {
        Id = 0;
        Name = string.Empty;
        Languages = string.Empty;
        Category = string.Empty;
        Source = string.Empty;
        Status = string.Empty;
        return this;
    }
    public ChallengeElement Build()
    {
        return new ChallengeElement(Id, Name, Languages, Category, Source, Status);
    }
}
