using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ProgressOfStudents.Reports;

internal class WordBuilder
{
    private readonly string _filePath;
    private readonly Document _document;
    private readonly Body _body;

    public WordBuilder(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentNullException(nameof(filePath));
        }
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        _filePath = filePath;
        _document = new Document();
        _body = _document.AppendChild(new Body());
    }

    public WordBuilder AddHeader(string header)
    {
        var paragraph = _body.AppendChild(new Paragraph());
        var run = paragraph.AppendChild(new Run());
        run.AppendChild(new RunProperties(new Bold()));
        run.AppendChild(new Text(header));
        return this;
    }

    public WordBuilder AddParagraph(string text)
    {
        var paragraph = _body.AppendChild(new Paragraph());
        var run = paragraph.AppendChild(new Run());
        run.AppendChild(new Text(text));
        return this;
    }

    public WordBuilder AddTable(int[] widths, List<string[]> data)
    {
        if (widths == null || widths.Length == 0)
        {
            throw new ArgumentNullException(nameof(widths));
        }
        if (data == null || data.Count == 0)
        {
            throw new ArgumentNullException(nameof(data));
        }

        var border = new EnumValue<BorderValues>(BorderValues.Single);

        var table = new Table(new TableProperties(
            new TableBorders(
                new TopBorder { Val = border, Size = 12 },
                new BottomBorder { Val = border, Size = 12 },
                new LeftBorder { Val = border, Size = 12 },
                new RightBorder { Val = border, Size = 12 },
                new InsideHorizontalBorder { Val = border, Size = 12 },
                new InsideVerticalBorder { Val = border, Size = 12 }),
            new TableWidth { Type = TableWidthUnitValues.Dxa, Width = widths.Sum().ToString() },
            new TableLayout { Type = TableLayoutValues.Fixed }),
            new TableGrid(widths.Select(w => new GridColumn { Width = w.ToString() })));

        table.AppendChild(new TableRow(data.First().Select((text, i) => new TableCell(
            new TableCellProperties(new TableCellWidth
            {
                Type = TableWidthUnitValues.Dxa,
                Width = widths[i].ToString()
            }),
            new Paragraph(new Run(new RunProperties(new Bold()), new Text(text)))))));

        foreach (var row in data.Skip(1))
        {
            table.AppendChild(new TableRow(row.Select((text, i) => new TableCell(
                new TableCellProperties(new TableCellWidth
                {
                    Type = TableWidthUnitValues.Dxa,
                    Width = widths[i].ToString()
                }),
                new Paragraph(new Run(new Text(text)))))));
        }

        _body.AppendChild(table);
        return this;
    }

    public void Build()
    {
        using var wordDocument = WordprocessingDocument.Create(
            _filePath, WordprocessingDocumentType.Document);
        var mainPart = wordDocument.AddMainDocumentPart();
        mainPart.Document = _document;
    }
}
