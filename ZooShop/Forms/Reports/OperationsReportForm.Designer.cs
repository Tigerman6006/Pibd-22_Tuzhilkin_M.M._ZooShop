
namespace ZooShop.Forms.Reports
{
    partial class OperationsReportForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblDateFrom;
        private System.Windows.Forms.Label lblDateTo;

        private System.Windows.Forms.ComboBox cmbCategories;

        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.DateTimePicker dtpDateTo;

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
            lblCategory = new System.Windows.Forms.Label();
            lblDateFrom = new System.Windows.Forms.Label();
            lblDateTo = new System.Windows.Forms.Label();

            cmbCategories = new System.Windows.Forms.ComboBox();

            dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            dtpDateTo = new System.Windows.Forms.DateTimePicker();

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
            lblTitle.Size = new System.Drawing.Size(300, 30);
            lblTitle.Text = "Отчёт по операциям";

            // lblCategory
            lblCategory.AutoSize = true;
            lblCategory.Font = new System.Drawing.Font(
                "Segoe UI", 10F);

            lblCategory.Location = new System.Drawing.Point(30, 85);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new System.Drawing.Size(140, 20);
            lblCategory.Text = "Категория товаров:";

            // cmbCategories
            cmbCategories.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            cmbCategories.Font = new System.Drawing.Font(
                "Segoe UI", 10F);

            cmbCategories.FormattingEnabled = true;
            cmbCategories.Location = new System.Drawing.Point(190, 82);
            cmbCategories.Name = "cmbCategories";
            cmbCategories.Size = new System.Drawing.Size(260, 28);
            cmbCategories.TabIndex = 0;

            // lblDateFrom
            lblDateFrom.AutoSize = true;
            lblDateFrom.Font = new System.Drawing.Font(
                "Segoe UI", 10F);

            lblDateFrom.Location = new System.Drawing.Point(30, 145);
            lblDateFrom.Name = "lblDateFrom";
            lblDateFrom.Size = new System.Drawing.Size(125, 20);
            lblDateFrom.Text = "Начальная дата:";

            // dtpDateFrom
            dtpDateFrom.Font = new System.Drawing.Font(
                "Segoe UI", 10F);

            dtpDateFrom.Format =
                System.Windows.Forms.DateTimePickerFormat.Custom;

            dtpDateFrom.CustomFormat = "dd.MM.yyyy";
            dtpDateFrom.Location = new System.Drawing.Point(190, 140);
            dtpDateFrom.Name = "dtpDateFrom";
            dtpDateFrom.Size = new System.Drawing.Size(260, 25);
            dtpDateFrom.TabIndex = 1;

            // lblDateTo
            lblDateTo.AutoSize = true;
            lblDateTo.Font = new System.Drawing.Font(
                "Segoe UI", 10F);

            lblDateTo.Location = new System.Drawing.Point(30, 200);
            lblDateTo.Name = "lblDateTo";
            lblDateTo.Size = new System.Drawing.Size(110, 20);
            lblDateTo.Text = "Конечная дата:";

            // dtpDateTo
            dtpDateTo.Font = new System.Drawing.Font(
                "Segoe UI", 10F);

            dtpDateTo.Format =
                System.Windows.Forms.DateTimePickerFormat.Custom;

            dtpDateTo.CustomFormat = "dd.MM.yyyy";
            dtpDateTo.Location = new System.Drawing.Point(190, 195);
            dtpDateTo.Name = "dtpDateTo";
            dtpDateTo.Size = new System.Drawing.Size(260, 25);
            dtpDateTo.TabIndex = 2;

            // btnExport
            btnExport.Font = new System.Drawing.Font(
                "Segoe UI",
                9F,
                System.Drawing.FontStyle.Bold);

            btnExport.Location = new System.Drawing.Point(190, 270);
            btnExport.Name = "btnExport";
            btnExport.Size = new System.Drawing.Size(150, 40);
            btnExport.TabIndex = 3;
            btnExport.Text = "Экспорт в Excel";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;

            // btnClose
            btnClose.DialogResult =
                System.Windows.Forms.DialogResult.Cancel;

            btnClose.Location = new System.Drawing.Point(350, 270);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(100, 40);
            btnClose.TabIndex = 4;
            btnClose.Text = "Закрыть";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;

            // OperationsReportForm
            AcceptButton = btnExport;
            CancelButton = btnClose;

            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;

            ClientSize = new System.Drawing.Size(490, 345);

            Controls.Add(lblTitle);
            Controls.Add(lblCategory);
            Controls.Add(cmbCategories);
            Controls.Add(lblDateFrom);
            Controls.Add(dtpDateFrom);
            Controls.Add(lblDateTo);
            Controls.Add(dtpDateTo);
            Controls.Add(btnExport);
            Controls.Add(btnClose);

            FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.FixedDialog;

            MaximizeBox = false;
            MinimizeBox = false;

            Name = "OperationsReportForm";
            StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;

            Text = "Отчёт по операциям";

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
