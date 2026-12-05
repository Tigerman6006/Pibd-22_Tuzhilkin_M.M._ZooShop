using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooShop.Entities
{
    public class ReportColumn
    {
        public string Name { get; set; }
        public int Width { get; set; }

        public ReportColumn(string name, int width = 1)
        {
            Name = name;
            Width = width;
        }
    }

    public class ReportTable
    {
        public List<ReportColumn> Columns { get; set; } = new();

        public List<List<object?>> Rows { get; set; } = new();

        public void Validate()
        {
            if (Columns.Count == 0)
                throw new InvalidOperationException(
                    "В таблице должна быть хотя бы одна колонка.");

            if (Columns.Any(c => string.IsNullOrWhiteSpace(c.Name)))
                throw new InvalidOperationException(
                    "Название колонки не может быть пустым.");

            if (Columns.Any(c => c.Width <= 0))
                throw new InvalidOperationException(
                    "Ширина колонки должна быть больше нуля.");

            foreach (var row in Rows)
            {
                if (row.Count != Columns.Count)
                    throw new InvalidOperationException(
                        "Количество ячеек в строке не совпадает с количеством колонок.");
            }
        }
    }

    public class ChartSlice
    {
        public string Name { get; set; }
        public double Value { get; set; }

        public ChartSlice(string name, double value)
        {
            Name = name;
            Value = value;
        }
    }
}
