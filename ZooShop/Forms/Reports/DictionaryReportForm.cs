
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZooShop.Builders;
using ZooShop.Entities;
using ZooShop.Services;
using Serilog;
using System.Linq;

namespace ZooShop.Forms.Reports
{
    public partial class DictionaryReportForm : Form
    {
        private readonly DictionaryReportService _reportService;

        public DictionaryReportForm(DictionaryReportService reportService)
        {
            InitializeComponent();
            _reportService = reportService;
        }

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < clbDictionaries.Items.Count; i++)
            {
                clbDictionaries.SetItemChecked(i, true);
            }
        }

        private void btnClearSelection_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < clbDictionaries.Items.Count; i++)
            {
                clbDictionaries.SetItemChecked(i, false);
            }
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            if (clbDictionaries.CheckedItems.Count == 0)
            {
                MessageBox.Show(
                    "Выберите хотя бы один справочник.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Сохранение отчёта Word",
                Filter = "Документ Word (*.docx)|*.docx",
                DefaultExt = "docx",
                AddExtension = true,
                FileName = "DictionaryReport.docx"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            btnExport.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                var selectedDictionaries = clbDictionaries.CheckedItems
                    .Cast<string>()
                    .ToList();

                Log.Information(
                    "Начато формирование Word-отчёта. Справочники: {Dictionaries}",
                    selectedDictionaries);

                await ExportReport(dialog.FileName);

                Log.Information(
                    "Word-отчёт успешно сформирован. Файл: {FilePath}. Справочники: {Dictionaries}",
                    dialog.FileName,
                    selectedDictionaries);

                MessageBox.Show(
                    "Отчёт успешно сформирован!",
                    "Готово",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Log.Error(
                    ex,
                    "Ошибка формирования Word-отчёта. Выбранные справочники: {Dictionaries}",
                    clbDictionaries.CheckedItems.Cast<string>().ToArray());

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

        private async Task ExportReport(string filePath)
        {
            using WordBuilder builder = new WordBuilder(filePath);

            foreach (string dictionaryName in clbDictionaries.CheckedItems)
            {
                Log.Information(
                    "Получение данных справочника: {DictionaryName}",
                    dictionaryName);

                ReportTable? table = await GetDictionaryTable(dictionaryName);

                if (table == null)
                    continue;

                builder.AddTitle(dictionaryName);
                builder.AddTable(table);

                Log.Information(
                    "Справочник {DictionaryName}: сформировано строк {RowCount}",
                    dictionaryName,
                    table.Rows.Count);
            }

            builder.Save();
        }

        private async Task<ReportTable?> GetDictionaryTable(string dictionaryName)
        {
            return dictionaryName switch
            {
                "Категории товаров" =>
                    await _reportService.GetCategories(),

                "Поставщики" =>
                    await _reportService.GetSuppliers(),

                "Товары" =>
                    await _reportService.GetProducts(),

                "Животные" =>
                    await _reportService.GetAnimals(),

                "Нормы запасов" =>
                    await _reportService.GetStockNorms(),

                "Условия хранения" =>
                    await _reportService.GetStorageConditions(),

                _ => null
            };
        }
    }
}

