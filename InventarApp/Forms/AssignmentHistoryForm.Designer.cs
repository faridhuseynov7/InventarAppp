namespace InventarApp.Forms
{
    partial class AssignmentHistoryForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.Label lblSummary;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblFilter = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnExportCsv = new System.Windows.Forms.Button();
            this.dgvHistory = new System.Windows.Forms.DataGridView();
            this.lblSummary = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.SuspendLayout();

            this.lblFilter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFilter.Location = new System.Drawing.Point(18, 18);
            this.lblFilter.Size = new System.Drawing.Size(70, 22);
            this.lblFilter.Text = "Status:";

            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbStatus.Location = new System.Drawing.Point(85, 14);
            this.cmbStatus.Size = new System.Drawing.Size(170, 26);
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.FilterChanged);

            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSearch.Location = new System.Drawing.Point(275, 18);
            this.lblSearch.Size = new System.Drawing.Size(65, 22);
            this.lblSearch.Text = "Axtarış:";

            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.Location = new System.Drawing.Point(342, 14);
            this.txtSearch.Size = new System.Drawing.Size(370, 26);
            this.txtSearch.TextChanged += new System.EventHandler(this.FilterChanged);

            this.btnExportCsv.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnExportCsv.FlatAppearance.BorderSize = 0;
            this.btnExportCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportCsv.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnExportCsv.ForeColor = System.Drawing.Color.White;
            this.btnExportCsv.Location = new System.Drawing.Point(735, 12);
            this.btnExportCsv.Size = new System.Drawing.Size(185, 32);
            this.btnExportCsv.Text = "Hesabatı İxrac Et (CSV)";
            this.btnExportCsv.UseVisualStyleBackColor = false;
            this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);

            this.dgvHistory.Location = new System.Drawing.Point(18, 56);
            this.dgvHistory.Size = new System.Drawing.Size(902, 415);

            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSummary.Location = new System.Drawing.Point(18, 480);
            this.lblSummary.Size = new System.Drawing.Size(500, 24);
            this.lblSummary.Text = "Cəmi qeyd sayı: 0";

            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(938, 515);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.dgvHistory);
            this.Controls.Add(this.btnExportCsv);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.lblFilter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "AssignmentHistoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Təhkimetmə və Qaytarılma Hərəkət Tarixçəsi (Audit)";
            this.Load += new System.EventHandler(this.AssignmentHistoryForm_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
