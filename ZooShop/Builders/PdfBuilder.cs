
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using ZooShop.Entities;

namespace ZooShop.Builders
{
    public class PdfBuilder : IDisposable
    {
        private readonly Document _document;
        private readonly Section _section;
        private readonly string _filePath;
        private bool _disposed;

        public PdfBuilder(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException(
                    "Не указан путь сохранения PDF.",
                    nameof(filePath));

            _filePath = filePath;

            _document = new Document();
            _document.Info.Title = "Отчёт ZooShop";
            _document.Info.Subject = "Отчёт по продажам";

            DefineStyles();

            _section = _document.AddSection();
            _section.PageSetup.PageFormat = PageFormat.A4;
            _section.PageSetup.TopMargin =
                Unit.FromCentimeter(2);
            _section.PageSetup.BottomMargin =
                Unit.FromCentimeter(2);
        }

        private void DefineStyles()
        {
            Style normal = _document.Styles["Normal"];
            normal.Font.Name = "Arial";
            normal.Font.Size = 10;

            Style heading = _document.Styles["Heading1"];
            heading.Font.Name = "Arial";
            heading.Font.Size = 18;
            heading.Font.Bold = true;
            heading.ParagraphFormat.Alignment =
                ParagraphAlignment.Center;
            heading.ParagraphFormat.SpaceAfter =
                Unit.FromCentimeter(0.5);
        }

        public PdfBuilder AddTitle(string title)
        {
            ThrowIfDisposed();

            Paragraph paragraph = _section.AddParagraph(
                title,
                "Heading1");

            paragraph.Format.SpaceAfter =
                Unit.FromCentimeter(0.7);

            return this;
        }

        public PdfBuilder AddText(string text)
        {
            ThrowIfDisposed();

            Paragraph paragraph = _section.AddParagraph(text);
            paragraph.Format.SpaceAfter =
                Unit.FromCentimeter(0.3);

            return this;
        }

        public PdfBuilder AddPieChart(List<ChartSlice> data)
        {
            ThrowIfDisposed();

            if (data == null || data.Count == 0)
                throw new ArgumentException(
                    "Нет данных для построения диаграммы.");

            if (data.Any(x => x.Value < 0))
                throw new ArgumentException(
                    "Значения диаграммы не могут быть отрицательными.");

            var validData = data
                .Where(x => x.Value > 0)
                .ToList();

            if (validData.Count == 0)
                throw new ArgumentException(
                    "Все значения диаграммы равны нулю.");

            Paragraph heading = _section.AddParagraph(
                "Распределение продаж по категориям");

            heading.Format.Font.Bold = true;
            heading.Format.Font.Size = 12;
            heading.Format.SpaceBefore =
                Unit.FromCentimeter(0.5);
            heading.Format.SpaceAfter =
                Unit.FromCentimeter(0.3);

            Chart chart = _section.AddChart(ChartType.Pie2D);

            chart.Width = Unit.FromCentimeter(16);
            chart.Height = Unit.FromCentimeter(10);

            Series series = chart.SeriesCollection.AddSeries();

            series.HasDataLabel = true;
            series.DataLabel.Type = DataLabelType.Percent;
            series.DataLabel.Position = DataLabelPosition.Center;

            foreach (ChartSlice slice in validData)
            {
                series.Add(slice.Value);
            }

            XSeries xSeries = chart.XValues.AddXSeries();

            foreach (ChartSlice slice in validData)
            {
                xSeries.Add(slice.Name);
            }

            chart.RightArea.AddLegend();

            return this;
        }

        public void Save()
        {
            ThrowIfDisposed();

            string? directory = Path.GetDirectoryName(_filePath);

            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            PdfDocumentRenderer renderer =
                new PdfDocumentRenderer
                {
                    Document = _document
                };

            renderer.RenderDocument();
            renderer.PdfDocument.Save(_filePath);
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(PdfBuilder));
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;
        }
    }
}
