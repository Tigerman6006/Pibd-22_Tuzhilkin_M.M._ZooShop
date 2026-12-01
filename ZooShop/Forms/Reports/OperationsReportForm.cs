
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
    public partial class OperationsReportForm : Form
    {
        private readonly OperationsReportService _reportService;

        public OperationsReportForm(
            OperationsReportService reportService)
        {
            InitializeComponent();

            _reportService = reportService;

            Load += OperationsReportForm_Load;
        }

        private async void OperationsReportForm_Load(
            object? sender,
            EventArgs e)
        {
            await LoadCategoriesAsync();
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                cmbCategories.Enabled = false;

                List<ProductCategory> categories =
                    await _reportService.GetCategoriesAsync();

                cmbCategories.DataSource = categories;
                cmbCategories.DisplayMember = "CategoryName";
                cmbCategories.ValueMember = "CategoryCode";

                if (categories.Count == 0)
                {
                    MessageBox.Show(
                        "Справочник категорий пуст.",
                        "Информация",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка загрузки категорий:\n{ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                cmbCategories.Enabled = true;
            }
        }

        private async void btnExport_Click(
            object? sender,
            EventArgs e)
        {
            if (cmbCategories.SelectedValue == null)
            {
                MessageBox.Show(
                    "Выберите категорию товаров.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DateTime dateFrom = DateTime.SpecifyKind(
                            dtpDateFrom.Value,
                            DateTimeKind.Utc);
            DateTime dateTo = DateTime.SpecifyKind(
                            dtpDateTo.Value,
                            DateTimeKind.Utc);

            if (dateFrom > dateTo)
            {
                MessageBox.Show(
                    "Начальная дата не может быть позже конечной.",
                    "Некорректный период",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Сохранение отчёта Excel",
                Filter = "Книга Excel (*.xlsx)|*.xlsx",
                DefaultExt = "xlsx",
                AddExtension = true,
                FileName = "OperationsReport.xlsx"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            btnExport.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                int categoryCode =
                    Convert.ToInt32(cmbCategories.SelectedValue);
                Log.Information(
                    "Начато формирование Excel-отчёта. Категория: {CategoryCode}, Название: {CategoryName}, Дата с: {DateFrom}, Дата по: {DateTo}",
                    categoryCode,
                    cmbCategories.Text,
                    dateFrom,
                    dateTo);
                ReportTable table =
                    await _reportService.GetOperationsAsync(
                        categoryCode,
                        dateFrom,
                        dateTo);

                if (table == null || table.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "За выбранный период операций не найдено.",
                        "Нет данных",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                using (ExcelBuilder builder =
                    new ExcelBuilder(dialog.FileName))
                {
                    builder.AddTitle("Отчёт по операциям");

                    builder.AddText(
                        $"Категория: {cmbCategories.Text}");

                    builder.AddText(
                        $"Период: {dateFrom:dd.MM.yyyy} — {dateTo:dd.MM.yyyy}");

                    builder.AddTable(
                        table,
                        addTotalRow: true,
                        totalColumns: new[] { 3, 4, 5, 6 });

                    builder.Save();
                    Log.Information(
                        "Excel-отчёт успешно сформирован. Файл: {FilePath}, Категория: {CategoryName}, Период: {DateFrom} - {DateTo}, Строк: {RowCount}",
                        dialog.FileName,
                        cmbCategories.Text,
                        dateFrom,
                        dateTo,
                        table.Rows.Count);
                }

                MessageBox.Show(
                    "Excel-отчёт успешно сформирован!",
                    "Готово",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Log.Error(
                    ex,
                    "Ошибка формирования Excel-отчёта. Категория: {CategoryCode}, Период: {DateFrom} - {DateTo}",
                    cmbCategories.SelectedValue,
                    dtpDateFrom.Value.Date,
                    dtpDateTo.Value.Date);

                MessageBox.Show(
                    $"Не удалось сформировать отчёт:\n\n{ex.Message}",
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
