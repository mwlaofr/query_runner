using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;

public static class CsvHelper
{
  public static List<string> GenerateDataTableAsCsv(string dbName, DataTable table, List<string> lines)
  {
    lines.Add($"Banco: {dbName}");
    var columns = table.Columns.Cast<DataColumn>().Select(c => Escape(c.ColumnName));
    lines.Add(string.Join(",", columns));

    foreach (DataRow row in table.Rows)
    {
      var values = row.ItemArray.Select(field => Escape(field?.ToString() ?? ""));
      lines.Add(string.Join(",", values));
    }

    lines.Add(""); // linha em branco para separar os bancos
    return lines;
  }

  public static void SaveDataTableAsCsv(List<string> lines, string fileName)
  {
    var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ResultadosCSV");
    Directory.CreateDirectory(folder);
    var filePath = Path.Combine(folder, fileName);
    File.WriteAllLines(filePath, lines, Encoding.UTF8);
  }

  private static string Escape(string value)
  {
    if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
    {
      value = value.Replace("\"", "\"\"");
      return $"\"{value}\"";
    }
    return value;
  }
}
