using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using PdfSharp.Fonts;

namespace ProgressOfStudents.Reports;

internal class PdfBuilder
{
    private readonly string _filePath;
    private readonly Document _document;

    static PdfBuilder()
    {
        GlobalFontSettings.UseWindowsFontsUnderWindows = true;
    }

    public PdfBuilder(string filePath)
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
        DefineStyles();
    }

    public PdfBuilder AddHeader(string header)
    {
        _document.AddSection().AddParagraph(header, "NormalBold");
        return this;
    }
    public PdfBuilder AddPieChart(string title, List<(string Caption, double Value)> data)
    {
        if (data == null || data.Count == 0)
        {
            return this;
        }
        var section = _document.LastSection ?? _document.AddSection();

        var titleParagraph = section.AddParagraph(title, "NormalBold");
        titleParagraph.Format.SpaceAfter = Unit.FromCentimeter(0.5);

        var chart = section.AddChart(ChartType.Pie2D);
        chart.Width = Unit.FromCentimeter(16);
        chart.Height = Unit.FromCentimeter(12);

        var series = chart.SeriesCollection.AddSeries();
        series.HasDataLabel = true;
        series.DataLabel.Type = DataLabelType.Percent;
        series.DataLabel.Position = DataLabelPosition.OutsideEnd;
        series.DataLabel.Font.Size = Unit.FromPoint(10);
        series.Add(data.Select(x => x.Value).ToArray());

        var xSeries = chart.XValues.AddXSeries();
        xSeries.Add(data.Select(x => x.Caption).ToArray());

        var legend = chart.RightArea.AddLegend();
        legend.LineFormat.Color = Colors.DarkGray;
        legend.LineFormat.Width = Unit.FromPoint(1);

        return this;
    }

    public void Build()
    {
        var renderer = new PdfDocumentRenderer
        {
            Document = _document
        };
        renderer.RenderDocument();
        renderer.PdfDocument.Save(_filePath);
    }

    private void DefineStyles()
    {
        var style = _document.Styles.AddStyle("NormalBold", StyleNames.Normal);
        style.Font.Bold = true;
        style.Font.Size = 16;
        style.ParagraphFormat.Alignment = ParagraphAlignment.Center;
        style.ParagraphFormat.SpaceAfter = Unit.FromCentimeter(1);
    }
}
