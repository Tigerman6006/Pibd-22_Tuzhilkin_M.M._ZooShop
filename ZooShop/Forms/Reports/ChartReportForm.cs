
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZooShop.Entities;
using ZooShop.Services;
using ZooShop.Builders;
using Serilog;

namespace ZooShop.Forms.Reports
{
    public partial class ChartReportForm : Form
    {
        private readonly ChartReportService _reportService;

        public ChartReportForm(ChartReportService reportService)
        {
            InitializeComponent();
            _reportService = reportService;

            dtpDate.Value = DateTime.Today;
        }

        private async void btnExport_Click(object? sender, EventArgs e)
        {
            DateTime selectedDate = DateTime.SpecifyKind(
                            dtpDate.Value,
                            DateTimeKind.Utc);

            using SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Сохранение PDF-отчёта",
                Filter = "PDF-документ (*.pdf)|*.pdf",
                DefaultExt = "pdf",
                AddExtension = true,
                FileName = $"SalesReport_{selectedDate:yyyy-MM-dd}.pdf"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            btnExport.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                List<ChartSlice> chartData =
                    await _reportService.GetChartDataAsync(selectedDate);

                if (chartData == null || chartData.Count == 0)
                {
                    MessageBox.Show(
                        "За выбранную дату продажи не найдены.",
                        "Нет данных",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }
                Log.Information(
                    "Начато формирование PDF-отчёта. Дата: {ReportDate}",
                    selectedDate);
                using PdfBuilder builder = new PdfBuilder(dialog.FileName);

                builder.AddTitle("Отчёт о продажах по категориям");

                builder.AddText(
                    $"Дата отчёта: {selectedDate:dd.MM.yyyy}");

                builder.AddText(
                    "Распределение суммы продаж по категориям товаров.");

                builder.AddPieChart(chartData);

                builder.Save();
                Log.Information(
                    "PDF-отчёт успешно сформирован. Файл: {FilePath}, Дата: {ReportDate}, Категорий: {CategoryCount}, Общая сумма: {TotalAmount}",
                    dialog.FileName,
                    selectedDate,
                    chartData.Count,
                    chartData.Sum(x => (decimal)x.Value));

                MessageBox.Show(
                    "PDF-отчёт успешно сформирован!",
                    "Готово",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Log.Error(
                    ex,
                    "Ошибка формирования PDF-отчёта. Дата: {ReportDate}",
                    selectedDate);

                MessageBox.Show(
                    $"Не удалось сформировать PDF-отчёт:\n\n{ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnExport.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}

