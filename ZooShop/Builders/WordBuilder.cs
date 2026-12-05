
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

            var tableProperties = new TableProperties(
                new TableWidth
                {
                    Width = "5000",
                    Type = TableWidthUnitValues.Pct
                },
                new TableLayout
                {
                    Type = TableLayoutValues.Fixed
                }
            );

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

            tableProperties.Append(borders);
            table.AppendChild(tableProperties);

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

            for (int i = 0; i < data.Columns.Count; i++)
            {
                headerRow.Append(
                    CreateCell(
                        data.Columns[i].Name,
                        true,
                        data.Columns[i].Width
                    )
                );
            }

            table.Append(headerRow);

            foreach (var row in data.Rows)
            {
                var tableRow = new TableRow();

                for (int i = 0; i < row.Count; i++)
                {
                    tableRow.Append(
                        CreateCell(
                            row[i]?.ToString() ?? "",
                            false,
                            data.Columns[i].Width
                        )
                    );
                }

                table.Append(tableRow);
            }

            _body.Append(table);

            return this;
        }

        private TableCell CreateCell(
            string text,
            bool bold,
            double width)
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
                        Width = (width * 1000).ToString(),
                        Type = TableWidthUnitValues.Dxa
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
