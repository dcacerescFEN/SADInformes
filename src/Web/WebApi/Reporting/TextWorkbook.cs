using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Xml;

namespace WebApi.Reporting;

/// <summary>Writes an XLSX workbook with text and numeric values.</summary>
public static class TextWorkbook
{
    private const string Spreadsheet = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

    public static byte[] Create(string sheetName, IReadOnlyList<string> headers,
        IEnumerable<IReadOnlyList<string?>> rows, bool writeIntegers = false) =>
        CreateWithNumbers(sheetName, headers, rows.Select(row => row.Select(cell =>
            writeIntegers && long.TryParse(cell, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
                ? (object)value : cell).ToArray()));

    public static byte[] CreateWithNumbers(string sheetName, IReadOnlyList<string> headers,
        IEnumerable<IReadOnlyList<object?>> rows) =>
        CreateSheets(new Sheet(sheetName, headers, rows));

    internal sealed record Sheet(string Name, IReadOnlyList<string>? Headers,
        IEnumerable<IReadOnlyList<object?>> Rows, bool Filter = false);

    internal static byte[] CreateSheets(params Sheet[] sheets)
    {
        var indices = Enumerable.Range(1, sheets.Length).ToArray();
        var types = string.Concat(indices.Select(index =>
            $"""<Override PartName="/xl/worksheets/sheet{index}.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>"""));
        var entries = string.Concat(indices.Select(index =>
            $"""<sheet name="{System.Security.SecurityElement.Escape(sheets[index - 1].Name)}" sheetId="{index}" r:id="rId{index}"/>"""));
        var relationships = string.Concat(indices.Select(index =>
            $"""<Relationship Id="rId{index}" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet{index}.xml"/>"""));
        var bookViews = sheets.Any(sheet => sheet.Filter) ? "<bookViews><workbookView/></bookViews>" : "";
        using var buffer = new MemoryStream();
        using (var zip = new ZipArchive(buffer, ZipArchiveMode.Create, leaveOpen: true))
        {
            WritePart(zip, "[Content_Types].xml", $"""
                <?xml version="1.0" encoding="utf-8"?>
                <Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
                  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
                  <Default Extension="xml" ContentType="application/xml"/>
                  <Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>
                  {types}
                </Types>
                """);
            WritePart(zip, "_rels/.rels", """
                <?xml version="1.0" encoding="utf-8"?>
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>
                </Relationships>
                """);
            WritePart(zip, "xl/workbook.xml", $"""
                <?xml version="1.0" encoding="utf-8"?>
                <workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships">
                  {bookViews}
                  <sheets>{entries}</sheets>
                </workbook>
                """);
            WritePart(zip, "xl/_rels/workbook.xml.rels", $"""
                <?xml version="1.0" encoding="utf-8"?>
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                  {relationships}
                </Relationships>
                """);
            foreach (var index in indices) WriteSheet(zip, index, sheets[index - 1]);
        }
        return buffer.ToArray();
    }

    private static void WriteSheet(ZipArchive zip, int index, Sheet sheet)
    {
        using var stream = zip.CreateEntry($"xl/worksheets/sheet{index}.xml").Open();
        using var xml = XmlWriter.Create(stream, new XmlWriterSettings { Encoding = new UTF8Encoding(false) });
        xml.WriteStartDocument();
        xml.WriteStartElement("worksheet", Spreadsheet);
        if (sheet.Filter)
        {
            xml.WriteStartElement("sheetViews", Spreadsheet);
            xml.WriteStartElement("sheetView", Spreadsheet);
            xml.WriteAttributeString("workbookViewId", "0");
            xml.WriteStartElement("pane", Spreadsheet);
            xml.WriteAttributeString("ySplit", "1");
            xml.WriteAttributeString("topLeftCell", "A2");
            xml.WriteAttributeString("activePane", "bottomLeft");
            xml.WriteAttributeString("state", "frozen");
            xml.WriteEndElement();
            xml.WriteEndElement();
            xml.WriteEndElement();
        }
        xml.WriteStartElement("sheetData", Spreadsheet);
        var number = 1;
        if (sheet.Headers is not null) WriteRow(xml, number++, sheet.Headers);
        foreach (var row in sheet.Rows) WriteRow(xml, number++, row);
        xml.WriteEndElement();
        if (sheet.Filter && sheet.Headers is { Count: > 0 } headers)
        {
            xml.WriteStartElement("autoFilter", Spreadsheet);
            xml.WriteAttributeString("ref", $"A1:{ColumnName(headers.Count)}{number - 1}");
            xml.WriteEndElement();
        }
        xml.WriteEndElement();
        xml.WriteEndDocument();
    }

    private static void WritePart(ZipArchive zip, string path, string content)
    {
        using var writer = new StreamWriter(zip.CreateEntry(path).Open(), new UTF8Encoding(false));
        writer.Write(content);
    }

    private static void WriteRow(XmlWriter xml, int number, IReadOnlyList<object?> cells)
    {
        xml.WriteStartElement("row", Spreadsheet);
        xml.WriteAttributeString("r", number.ToString(CultureInfo.InvariantCulture));
        for (var index = 0; index < cells.Count; index++)
        {
            xml.WriteStartElement("c", Spreadsheet);
            xml.WriteAttributeString("r", $"{ColumnName(index + 1)}{number}");
            if (cells[index] is int or long or decimal)
            {
                xml.WriteElementString("v", Spreadsheet, Convert.ToString(cells[index], CultureInfo.InvariantCulture));
                xml.WriteEndElement();
                continue;
            }
            xml.WriteAttributeString("t", "inlineStr");
            xml.WriteStartElement("is", Spreadsheet);
            xml.WriteStartElement("t", Spreadsheet);
            xml.WriteAttributeString("xml", "space", null, "preserve");
            xml.WriteString(cells[index]?.ToString() ?? "");
            xml.WriteEndElement();
            xml.WriteEndElement();
            xml.WriteEndElement();
        }
        xml.WriteEndElement();
    }

    private static string ColumnName(int column)
    {
        var name = "";
        while (column > 0)
        {
            column--;
            name = (char)('A' + column % 26) + name;
            column /= 26;
        }
        return name;
    }
}
