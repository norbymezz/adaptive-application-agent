using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WindowsNotepadInsertion;

public static class ReportManager
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public static void Save(string reportsRoot, TestExecutionReport report)
    {
        string runDirectory = Path.Combine(reportsRoot, "runs", report.RunId);
        Directory.CreateDirectory(runDirectory);

        string reportPath = Path.Combine(runDirectory, $"{report.TestId}.json");
        File.WriteAllText(
            reportPath,
            JsonSerializer.Serialize(report, JsonOptions),
            new UTF8Encoding(false));

        string summaryPath = Path.Combine(reportsRoot, "batch-summary.csv");
        bool writeHeader = !File.Exists(summaryPath);
        using var writer = new StreamWriter(summaryPath, append: true, new UTF8Encoding(false));
        if (writeHeader)
            writer.WriteLine("RunId,TestId,StartedAt,Outcome,RequestedEvents,AcceptedEvents,ExactMatch,ReportPath");

        string reportRelative = Path.GetRelativePath(reportsRoot, reportPath).Replace('\\', '/');
        writer.WriteLine(string.Join(",",
            Csv(report.RunId),
            Csv(report.TestId),
            Csv(report.StartedAt.ToString("O")),
            Csv(report.Outcome.ToString()),
            Csv(report.InputExecution?.RequestedEventCount.ToString() ?? ""),
            Csv(report.InputExecution?.AcceptedEventCount.ToString() ?? ""),
            Csv(report.Verification?.IsExactMatch.ToString() ?? ""),
            Csv(reportRelative)));
        Console.WriteLine($"Informe: {reportPath}");
    }

    private static string Csv(string value) => $"\"{value.Replace("\"", "\"\"", StringComparison.Ordinal)}\"";
}
