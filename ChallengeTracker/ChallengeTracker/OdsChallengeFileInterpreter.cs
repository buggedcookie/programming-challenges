using OfficeIMO.OpenDocument;

namespace ChallengeTracker;

public class OdsChallengeFileInterpreter
{
    public List<Challenge> InterpretFile(string odsFilePath)
    {
        List<Challenge> output = new();
        ChallengeBuilder builder = new();
        using (OdsDocument workbook = OdsDocument.Load(odsFilePath))
        {
            foreach (OdsSheet sheet in workbook.Sheets)
            {
                if (sheet.UsedRange is not OdsUsedRange used) continue;
                for (long row = used.FirstRow; row <= used.LastRow; row++)
                {
                    if (row == 0) continue;
                    for (long column = used.FirstColumn; column <= used.LastColumn; column++)
                    {
                        BuildChallengeElement(sheet, row, column, builder);
                    }

                    output.Add(builder.Build());
                    builder.Clear();
                }
            }
        }
        return output;
    }

    private void BuildChallengeElement(OdsSheet sheet, long row, long column, ChallengeBuilder builder)
    {
        string columnText = sheet.Cell(row, column).Text;
        switch (sheet.Cell(0, column).Text.ToLower())
        {
            case "id":
                builder.WithId((int.TryParse(columnText, out var n) ? n : -1));
                break;
            case "name":
                builder.WithName(!string.IsNullOrEmpty(columnText) ? columnText : "---");
                break;
            case "languages":
                builder.WithLanguages(!string.IsNullOrEmpty(columnText) ? columnText : "---");
                break;
            case "category":
                builder.WithCategory(!string.IsNullOrEmpty(columnText) ? columnText : "---");
                break;
            case "source":
                builder.WithSource(!string.IsNullOrEmpty(columnText) ? columnText : "./");
                break;
            case "status":
                builder.WithStatus(GetStatusFromText(columnText));
                break;
        }
        Console.ResetColor();
    }

    ProgressionStatus GetStatusFromText(string text)
    {
        switch(text.ToLower())
        {
            case "completed":
                return ProgressionStatus.Completed;
            case "in progress":
                return ProgressionStatus.InProgress;
            case "abandoned":
                return ProgressionStatus.Abandoned;
            case "paused":
                return ProgressionStatus.Paused;
            case "not started":
                return ProgressionStatus.NotStarted;
            default: return ProgressionStatus.Unknown;
        }
    }
}