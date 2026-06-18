using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Taskflow.App.Services;

/// <summary>Exports plain text and CSV files to disk.</summary>
public class ExportService
{
    /// <summary>Writes the given text content to a file (UTF-8).</summary>
    public void ExportText(string path, string content)
        => File.WriteAllText(path, content, Encoding.UTF8);

    /// <summary>Writes a CSV file from headers and rows, separated by semicolons (German Excel style).</summary>
    public void ExportCsv(string path, IEnumerable<string> headers, IEnumerable<IEnumerable<string>> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(";", Escape(headers)));
        foreach (var row in rows)
        {
            sb.AppendLine(string.Join(";", Escape(row)));
        }
        File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
    }

    private static IEnumerable<string> Escape(IEnumerable<string> values)
    {
        foreach (var value in values)
        {
            var v = value ?? string.Empty;
            if (v.Contains(';') || v.Contains('"') || v.Contains('\n'))
            {
                v = "\"" + v.Replace("\"", "\"\"") + "\"";
            }
            yield return v;
        }
    }
}
