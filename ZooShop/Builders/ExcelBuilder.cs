
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using ZooShop.Entities;

namespace ZooShop.Builders
{
    public class ExcelBuilder:IDisposable
    {
        private readonly XLWorkbook _workbook;
        private readonly IXLWorksheet _worksheet;
        private readonly string _filePath;
        private int _currentRow = 1;

        public ExcelBuilder(string filePath)
        {
            _filePath = filePath;
            _workbook = new XLWorkbook();
            _worksheet = _workbook.Worksheets.Add("Отчёт");
        }

        public ExcelBuilder AddTitle(string title)
        {
            var cell = _worksheet.Cell(_currentRow, 1);

            cell.Value = title;
            cell.Style.Font.Bold = true;
            cell.Style.Font.FontSize = 18;
            cell.Style.Alignment.Horizontal =
                XLAlignmentHorizontalValues.Center;

            _worksheet.Range(
                _currentRow, 1, _currentRow, 5
            ).Merge();

            _currentRow += 2;

            return this;
        }

        public ExcelBuilder AddText(string text)
        {
            _worksheet.Cell(_currentRow, 1).Value = text;
            _currentRow += 2;

            return this;
        }

        public ExcelBuilder AddTable(
            ReportTable data,
            bool addTotalRow = false,
            IEnumerable<int>? totalColumns = null)
        {
            data.Validate();

            var columnsToTotal = (totalColumns ?? Enumerable.Empty<int>())
                .ToHashSet();

            foreach (int index in columnsToTotal)
            {
                if (index < 0 || index >= data.Columns.Count)
                    throw new ArgumentOutOfRangeException(
                        nameof(totalColumns),
                        "Указан неверный индекс итоговой колонки.");

                foreach (var row in data.Rows)
                {
                    if (row[index] == null ||
                        !IsNumeric(row[index]!))
                    {
                        throw new InvalidOperationException(
                            $"Колонка '{data.Columns[index].Name}' " +
                            "должна содержать числовые значения.");
                    }
                }
            }

            int startRow = _currentRow;

            for (int column = 0;
                 column < data.Columns.Count;
                 column++)
            {
                var cell = _worksheet.Cell(
                    startRow, column + 1);

                cell.Value = data.Columns[column].Name;
                cell.Style.Font.Bold = true;
                cell.Style.Alignment.Horizontal =
                    XLAlignmentHorizontalValues.Center;
            }

            for (int row = 0; row < data.Rows.Count; row++)
            {
                for (int column = 0;
                     column < data.Columns.Count;
                     column++)
                {
                    SetCellValue(
                        _worksheet.Cell(startRow + row + 1, column + 1),
                        data.Rows[row][column]);
                }
            }

            int lastDataRow = startRow + data.Rows.Count;
            int lastColumn = data.Columns.Count;

            var tableRange = _worksheet.Range(
                startRow,
                1,
                Math.Max(lastDataRow, startRow),
                lastColumn);

            tableRange.Style.Border.OutsideBorder =
                XLBorderStyleValues.Thin;

            tableRange.Style.Border.InsideBorder =
                XLBorderStyleValues.Thin;

            tableRange.Style.Alignment.Vertical =
                XLAlignmentVerticalValues.Center;

            for (int column = 0;
                 column < data.Columns.Count;
                 column++)
            {
                _worksheet.Column(column + 1).Width =
                    data.Columns[column].Width * 15;
            }

            if (addTotalRow)
            {
                int totalRow = lastDataRow + 1;

                _worksheet.Cell(totalRow, 1).Value = "Итого";

                foreach (int index in columnsToTotal)
                {
                    decimal sum = data.Rows.Sum(
                        row => Convert.ToDecimal(row[index]));

                    _worksheet.Cell(
                        totalRow, index + 1).Value = sum;
                }

                var range = _worksheet.Range(
                    totalRow, 1, totalRow, lastColumn);

                range.Style.Font.Bold = true;

                range.Style.Border.OutsideBorder =
                    XLBorderStyleValues.Thin;

                range.Style.Border.InsideBorder =
                    XLBorderStyleValues.Thin;
            }

            _currentRow =
                (addTotalRow ? lastDataRow + 1 : lastDataRow) + 2;

            return this;
        }

        private bool IsNumeric(object value)
        {
            return value is byte ||
                   value is short ||
                   value is int ||
                   value is long ||
                   value is float ||
                   value is double ||
                   value is decimal;
        }

        private void SetCellValue(IXLCell cell, object? value)
        {
            switch (value)
            {
                case null:
                    cell.Value = "";
                    break;
                case int number:
                    cell.Value = number;
                    break;
                case long number:
                    cell.Value = number;
                    break;
                case decimal number:
                    cell.Value = number;
                    break;
                case double number:
                    cell.Value = number;
                    break;
                case float number:
                    cell.Value = number;
                    break;
                case DateTime date:
                    cell.Value = date;
                    break;
                case bool boolean:
                    cell.Value = boolean;
                    break;
                default:
                    cell.Value = value.ToString() ?? "";
                    break;
            }
        }

        public void Save()
        {
            _worksheet.Columns().AdjustToContents();
            _workbook.SaveAs(_filePath);
        }

        public void Dispose()
        {
            _workbook?.Dispose();
        }
    }
}

