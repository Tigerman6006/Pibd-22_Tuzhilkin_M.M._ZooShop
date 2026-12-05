
namespace ZooShop.Forms.Reports
{
    partial class ChartReportForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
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
            lblDate = new System.Windows.Forms.Label();
            dtpDate = new System.Windows.Forms.DateTimePicker();
            btnExport = new System.Windows.Forms.Button();
            btnClose = new System.Windows.Forms.Button();

            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font(
                "Segoe UI",
                16F,
                System.Drawing.FontStyle.Bold);

            lblTitle.Location = new System.Drawing.Point(25, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(290, 30);
            lblTitle.Text = "Отчёт по продажам";

            // lblDescription
            lblDescription.AutoSize = true;
            lblDescription.Font = new System.Drawing.Font(
                "Segoe UI", 9F);

            lblDescription.Location = new System.Drawing.Point(30, 70);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new System.Drawing.Size(390, 35);
            lblDescription.Text =
                "Формирование PDF-отчёта с круговой диаграммой " +
                "распределения продаж по категориям.";

            // lblDate
            lblDate.AutoSize = true;
            lblDate.Font = new System.Drawing.Font(
                "Segoe UI", 10F);

            lblDate.Location = new System.Drawing.Point(30, 135);
            lblDate.Name = "lblDate";
            lblDate.Size = new System.Drawing.Size(105, 20);
            lblDate.Text = "Дата отчёта:";

            // dtpDate
            dtpDate.Font = new System.Drawing.Font(
                "Segoe UI", 10F);

            dtpDate.Format =
                System.Windows.Forms.DateTimePickerFormat.Custom;

            dtpDate.CustomFormat = "dd.MM.yyyy";
            dtpDate.Location = new System.Drawing.Point(160, 130);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new System.Drawing.Size(230, 25);
            dtpDate.TabIndex = 0;

            // btnExport
            btnExport.Font = new System.Drawing.Font(
                "Segoe UI",
                9F,
                System.Drawing.FontStyle.Bold);

            btnExport.Location = new System.Drawing.Point(160, 205);
            btnExport.Name = "btnExport";
            btnExport.Size = new System.Drawing.Size(150, 40);
            btnExport.TabIndex = 1;
            btnExport.Text = "Экспорт в PDF";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;

            // btnClose
            btnClose.DialogResult =
                System.Windows.Forms.DialogResult.Cancel;

            btnClose.Location = new System.Drawing.Point(320, 205);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(100, 40);
            btnClose.TabIndex = 2;
            btnClose.Text = "Закрыть";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;

            // ChartReportForm
            AcceptButton = btnExport;
            CancelButton = btnClose;

            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;

            ClientSize = new System.Drawing.Size(460, 285);

            Controls.Add(lblTitle);
            Controls.Add(lblDescription);
            Controls.Add(lblDate);
            Controls.Add(dtpDate);
            Controls.Add(btnExport);
            Controls.Add(btnClose);

            FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.FixedDialog;

            MaximizeBox = false;
            MinimizeBox = false;

            Name = "ChartReportForm";
            StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;

            Text = "Отчёт по продажам";

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
