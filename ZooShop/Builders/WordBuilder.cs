
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using ZooShop.Entities;

namespace ZooShop.Builders
{
    public class WordBuilder : IDisposable
    {
        private readonly WordprocessingDocument _document;
        private readonly Body _body;

        public WordBuilder(string filePath)
        {
            _document = WordprocessingDocument.Create(
                filePath,
                WordprocessingDocumentType.Document);

            var mainPart = _document.AddMainDocumentPart();
            mainPart.Document = new Document(new Body());

            _body = mainPart.Document.Body!;
        }

        public WordBuilder AddTitle(string title)
        {
            var paragraph = new Paragraph(
                new ParagraphProperties(
                    new Justification
                    {
                        Val = JustificationValues.Center
                    }),
                new Run(
                    new RunProperties(
                        new Bold(),
                        new FontSize { Val = "32" }),
                    new Text(title)
                )
            );

            _body.Append(paragraph);
            return this;
        }

        public WordBuilder AddText(string text)
        {
            _body.Append(
                new Paragraph(
                    new Run(new Text(text)
                    {
                        Space = SpaceProcessingModeValues.Preserve
                    })
                )
            );

            return this;
        }

        public WordBuilder AddTable(ReportTable data)
        {
            data.Validate();

            var table = new Table();

            var borders = new TableBorders(
                new TopBorder
                {
                    Val = BorderValues.Single,
                    Size = 8
                },
                new BottomBorder
                {
                    Val = BorderValues.Single,
                    Size = 8
                },
                new LeftBorder
                {
                    Val = BorderValues.Single,
                    Size = 8
                },
                new RightBorder
                {
                    Val = BorderValues.Single,
                    Size = 8
                },
                new InsideHorizontalBorder
                {
                    Val = BorderValues.Single,
                    Size = 6
                },
                new InsideVerticalBorder
                {
                    Val = BorderValues.Single,
                    Size = 6
                }
            );

            table.AppendChild(
                new TableProperties(borders)
            );

            var firstColumn = data.Columns.First();

            var otherColumns = data.Columns
                .Skip(1)
                .Select(column => column.Name);

            var headers = new[] { firstColumn.Name }
                .Concat(otherColumns)
                .ToList();

            var grid = new TableGrid();

            foreach (var column in data.Columns)
            {
                grid.Append(
                    new GridColumn
                    {
                        Width = (column.Width * 1000).ToString()
                    });
            }

            table.Append(grid);

            var headerRow = new TableRow();

            foreach (var header in headers)
            {
                headerRow.Append(
                    CreateCell(header, true));
            }

            table.Append(headerRow);

            foreach (var row in data.Rows)
            {
                var tableRow = new TableRow();

                foreach (var value in row)
                {
                    tableRow.Append(
                        CreateCell(value?.ToString() ?? "", false));
                }

                table.Append(tableRow);
            }

            _body.Append(table);

            return this;
        }

        private TableCell CreateCell(string text, bool bold)
        {
            var runProperties = new RunProperties();

            if (bold)
                runProperties.Append(new Bold());

            var run = new Run(
                runProperties,
                new Text(text)
                {
                    Space = SpaceProcessingModeValues.Preserve
                });

            return new TableCell(
                new TableCellProperties(
                    new TableCellWidth
                    {
                        Type = TableWidthUnitValues.Auto
                    }),
                new Paragraph(run)
            );
        }

        public void Save()
        {
            _document.MainDocumentPart!.Document.Save();
        }

        public void Dispose()
        {
            Save();
            _document.Dispose();
        }
    }
}

