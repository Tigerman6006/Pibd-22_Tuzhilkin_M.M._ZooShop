
namespace ZooShop.Forms.Reports
{
    partial class DictionaryReportForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.CheckedListBox clbDictionaries;
        private System.Windows.Forms.Button btnSelectAll;
        private System.Windows.Forms.Button btnClearSelection;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new System.Windows.Forms.Label();
            lblDescription = new System.Windows.Forms.Label();
            clbDictionaries = new System.Windows.Forms.CheckedListBox();
            btnSelectAll = new System.Windows.Forms.Button();
            btnClearSelection = new System.Windows.Forms.Button();
            btnExport = new System.Windows.Forms.Button();
            btnClose = new System.Windows.Forms.Button();

            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font(
                "Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(25, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(290, 30);
            lblTitle.Text = "Экспорт справочников";

            // lblDescription
            lblDescription.AutoSize = true;
            lblDescription.Font = new System.Drawing.Font(
                "Segoe UI", 9F);
            lblDescription.Location = new System.Drawing.Point(28, 65);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new System.Drawing.Size(350, 20);
            lblDescription.Text =
                "Выберите справочники для добавления в Word-документ:";

            // clbDictionaries
            clbDictionaries.CheckOnClick = true;
            clbDictionaries.Font = new System.Drawing.Font(
                "Segoe UI", 10F);
            clbDictionaries.FormattingEnabled = true;
            clbDictionaries.Items.AddRange(new object[]
            {
                "Категории товаров",
                "Поставщики",
                "Товары",
                "Животные",
                "Нормы запасов",
                "Условия хранения"
            });
            clbDictionaries.Location = new System.Drawing.Point(30, 100);
            clbDictionaries.Name = "clbDictionaries";
            clbDictionaries.Size = new System.Drawing.Size(420, 160);
            clbDictionaries.TabIndex = 0;

            // btnSelectAll
            btnSelectAll.Location = new System.Drawing.Point(30, 275);
            btnSelectAll.Name = "btnSelectAll";
            btnSelectAll.Size = new System.Drawing.Size(150, 35);
            btnSelectAll.TabIndex = 1;
            btnSelectAll.Text = "Выбрать все";
            btnSelectAll.UseVisualStyleBackColor = true;
            btnSelectAll.Click += btnSelectAll_Click;

            // btnClearSelection
            btnClearSelection.Location = new System.Drawing.Point(190, 275);
            btnClearSelection.Name = "btnClearSelection";
            btnClearSelection.Size = new System.Drawing.Size(150, 35);
            btnClearSelection.TabIndex = 2;
            btnClearSelection.Text = "Снять выделение";
            btnClearSelection.UseVisualStyleBackColor = true;
            btnClearSelection.Click += btnClearSelection_Click;

            // btnExport
            btnExport.Font = new System.Drawing.Font(
                "Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnExport.Location = new System.Drawing.Point(190, 335);
            btnExport.Name = "btnExport";
            btnExport.Size = new System.Drawing.Size(150, 40);
            btnExport.TabIndex = 3;
            btnExport.Text = "Экспорт в Word";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;

            // btnClose
            btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnClose.Location = new System.Drawing.Point(350, 335);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(100, 40);
            btnClose.TabIndex = 4;
            btnClose.Text = "Закрыть";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += (sender, e) => Close();

            // DictionaryReportForm
            AcceptButton = btnExport;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new System.Drawing.Size(480, 405);
            Controls.Add(lblTitle);
            Controls.Add(lblDescription);
            Controls.Add(clbDictionaries);
            Controls.Add(btnSelectAll);
            Controls.Add(btnClearSelection);
            Controls.Add(btnExport);
            Controls.Add(btnClose);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DictionaryReportForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Отчёт по справочникам";

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
