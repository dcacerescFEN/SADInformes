using System.Globalization;
using System.Text;
using Application.Reports.Cadfpreg.TeacherPayroll.Queries.GetTeacherPayroll;
using MigraDoc.DocumentObjectModel;
using MigraDoc.Rendering;
using PdfSharp.Fonts;

namespace WebApi.Reporting;

internal static class TeacherPayrollExport
{
    private static readonly string[] TeacherHeaders =
        ["RUT", "Primer nombre", "Segundo nombre", "Primer apellido", "Segundo apellido", "Correo",
         "Grado académico", "Departamento", "Jerarquía", "Período"];
    private static readonly string[] CourseHeaders =
        ["Código cátedra", "Sección", "Cátedra", "Curso Core", "Área curso", "Descripción de pago",
         "Tipo de pago", "Horas dedicadas", "1 clase a la semana"];

    internal static TeacherPayrollRowDTO[] Filter(TeacherPayrollRowDTO[] rows, string? search)
    {
        var term = search?.Trim();
        return string.IsNullOrEmpty(term) ? rows : rows
            .Where(row => TeacherValues(row).Concat(row.Courses.SelectMany(CourseValues))
                .Any(value => value?.Contains(term, StringComparison.OrdinalIgnoreCase) == true)).ToArray();
    }

    internal static byte[] Excel(TeacherPayrollRowDTO[] rows) =>
        TextWorkbook.Create("Nómina Pago Docentes", Headers(rows), rows.Select(Values));

    internal static byte[] Csv(TeacherPayrollRowDTO[] rows)
    {
        using var output = new MemoryStream();
        var courseCount = rows.Max(row => row.Courses.Length);
        using (var writer = new StreamWriter(output, new UTF8Encoding(true), leaveOpen: true))
        {
            writer.NewLine = "\r\n";
            writer.WriteLine(string.Join(';', Headers(rows).Select(CsvCell)));
            foreach (var row in rows)
            {
                var cells = Values(row).Concat(Enumerable.Repeat<string?>(null,
                    (courseCount - row.Courses.Length) * CourseHeaders.Length));
                writer.WriteLine(string.Join(';', cells.Select(CsvCell)));
            }
        }
        return output.ToArray();
    }

    internal static byte[] Pdf(string period, TeacherPayrollRowDTO[] rows)
    {
        GlobalFontSettings.FontResolver ??= new CarlitoFontResolver();
        var document = new Document();
        var normal = document.Styles["Normal"]!;
        normal.Font.Name = "Carlito";
        normal.Font.Size = 8;

        // Una tabla por posición de cátedra mantiene las columnas legibles en papel Legal.
        var courseCount = rows.Max(row => row.Courses.Length);
        for (var index = 0; index < courseCount; index++)
        {
            var section = document.AddSection();
            section.PageSetup.PageFormat = PageFormat.Legal;
            section.PageSetup.Orientation = Orientation.Landscape;
            section.PageSetup.TopMargin = Unit.FromCentimeter(1.25);
            section.PageSetup.BottomMargin = Unit.FromCentimeter(1.25);
            section.PageSetup.LeftMargin = Unit.FromCentimeter(1.25);
            section.PageSetup.RightMargin = Unit.FromCentimeter(1.25);
            var title = section.AddParagraph($"Nómina Pago Docentes · {period} · Cátedra {index + 1}");
            title.Format.Font.Size = 14;
            title.Format.Font.Bold = true;
            title.Format.SpaceAfter = Unit.FromCentimeter(0.4);

            var table = section.AddTable();
            table.Borders.Width = 0.35;
            table.Borders.Color = Colors.Gray;
            // El período se indica en el título de cada sección.
            double[] widths = [1.8, 1.4, 1.4, 1.55, 1.55, 3.1, 1.95, 1.65, 1.5,
                1.6, 0.95, 2.85, 0.9, 1.7, 2.45, 2.45, 1.05, 1.25];
            foreach (var width in widths) table.AddColumn(Unit.FromCentimeter(width));
            var header = table.AddRow();
            header.HeadingFormat = true;
            header.Shading.Color = Color.FromRgb(45, 65, 84);
            header.Format.Font.Color = Colors.White;
            header.Format.Font.Bold = true;
            var headings = TeacherHeaders.SkipLast(1).Concat(CourseHeaders).ToArray();
            for (var cell = 0; cell < headings.Length; cell++)
                header.Cells[cell].AddParagraph(headings[cell]);

            foreach (var teacher in rows.Where(row => row.Courses.Length > index))
            {
                var row = table.AddRow();
                var values = TeacherValues(teacher).SkipLast(1).Concat(CourseValues(teacher.Courses[index])).ToArray();
                for (var cell = 0; cell < values.Length; cell++)
                    row.Cells[cell].AddParagraph(values[cell] ?? "");
            }
        }

        var renderer = new PdfDocumentRenderer { Document = document };
        renderer.RenderDocument();
        using var stream = new MemoryStream();
        renderer.PdfDocument.Save(stream, false);
        return stream.ToArray();
    }

    private static string[] Headers(TeacherPayrollRowDTO[] rows) => TeacherHeaders
        .Concat(Enumerable.Range(1, rows.Max(row => row.Courses.Length))
            .SelectMany(index => CourseHeaders.Select(header => $"{header} ({index})"))).ToArray();

    private static string?[] Values(TeacherPayrollRowDTO row) =>
        [.. TeacherValues(row), .. row.Courses.SelectMany(CourseValues)];

    private static string?[] TeacherValues(TeacherPayrollRowDTO row) =>
        [row.Rut, row.FirstName, row.MiddleName, row.FirstSurname, row.SecondSurname, row.Email,
         row.Degree, row.Department, row.Rank, row.Period];

    private static string?[] CourseValues(TeacherPayrollCourseDTO course) =>
        [course.Code, course.Section, course.Name, course.Core, course.Area, course.Payment, course.Payment,
         course.Hours.ToString(CultureInfo.InvariantCulture), course.OneClassPerWeek];

    private static string CsvCell(string? value)
    {
        if (string.IsNullOrEmpty(value)) return "\"\"";
        var first = value.TrimStart().FirstOrDefault();
        if (first is '=' or '+' or '-' or '@' || value[0] is '\t' or '\r' or '\n') value = "'" + value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}
