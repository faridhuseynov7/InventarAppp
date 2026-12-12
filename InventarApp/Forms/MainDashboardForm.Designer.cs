namespace InventarApp.Forms
{
    partial class MainDashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblUserBadge;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavItems;
        private System.Windows.Forms.Button btnNavEmployees;
        private System.Windows.Forms.Button btnNavHistory;
        private System.Windows.Forms.Button btnNavAdmin;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Panel cardTotalItems;
        private System.Windows.Forms.Label lblTotalTitle;
        private System.Windows.Forms.Label lblTotalItemsValue;
        private System.Windows.Forms.Panel cardAvailableItems;
        private System.Windows.Forms.Label lblAvailTitle;
        private System.Windows.Forms.Label lblAvailableItemsValue;
        private System.Windows.Forms.Panel cardActiveLoans;
        private System.Windows.Forms.Label lblLoansTitle;
        private System.Windows.Forms.Label lblActiveLoansValue;
        private System.Windows.Forms.Panel cardQuota;
        private System.Windows.Forms.Label lblQuotaTitle;
        private System.Windows.Forms.Label lblEmployeeQuotaValue;
        private System.Windows.Forms.Panel pnlActionBox;
        private System.Windows.Forms.Label lblSelectItem;
        private System.Windows.Forms.ComboBox cmbItem;
        private System.Windows.Forms.Label lblSelectEmp;
        private System.Windows.Forms.ComboBox cmbEmployee;
        private System.Windows.Forms.Button btnAssign;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvAssignments;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblUserBadge = new System.Windows.Forms.Label();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.btnNavItems = new System.Windows.Forms.Button();
            this.btnNavEmployees = new System.Windows.Forms.Button();
            this.btnNavHistory = new System.Windows.Forms.Button();
            this.btnNavAdmin = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();

            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblPageTitle = new System.Windows.Forms.Label();

            this.cardTotalItems = new System.Windows.Forms.Panel();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.lblTotalItemsValue = new System.Windows.Forms.Label();

            this.cardAvailableItems = new System.Windows.Forms.Panel();
            this.lblAvailTitle = new System.Windows.Forms.Label();
            this.lblAvailableItemsValue = new System.Windows.Forms.Label();

            this.cardActiveLoans = new System.Windows.Forms.Panel();
            this.lblLoansTitle = new System.Windows.Forms.Label();
            this.lblActiveLoansValue = new System.Windows.Forms.Label();

            this.cardQuota = new System.Windows.Forms.Panel();
            this.lblQuotaTitle = new System.Windows.Forms.Label();
            this.lblEmployeeQuotaValue = new System.Windows.Forms.Label();

            this.pnlActionBox = new System.Windows.Forms.Panel();
            this.lblSelectItem = new System.Windows.Forms.Label();
            this.cmbItem = new System.Windows.Forms.ComboBox();
            this.lblSelectEmp = new System.Windows.Forms.Label();
            this.cmbEmployee = new System.Windows.Forms.ComboBox();
            this.btnAssign = new System.Windows.Forms.Button();
            this.btnReturn = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvAssignments = new System.Windows.Forms.DataGridView();

            this.pnlSidebar.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.cardTotalItems.SuspendLayout();
            this.cardAvailableItems.SuspendLayout();
            this.cardActiveLoans.SuspendLayout();
            this.cardQuota.SuspendLayout();
            this.pnlActionBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssignments)).BeginInit();
            this.SuspendLayout();

            // Sidebar
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(235, 680);

            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(20, 22);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(195, 34);
            this.lblLogo.Text = "INVENTAR PRO";

            this.lblUserBadge.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblUserBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblUserBadge.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblUserBadge.Location = new System.Drawing.Point(16, 65);
            this.lblUserBadge.Name = "lblUserBadge";
            this.lblUserBadge.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.lblUserBadge.Size = new System.Drawing.Size(203, 46);
            this.lblUserBadge.Text = "İstifadəçi: Admin";

            // Navigation buttons
            this.btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavDashboard.ForeColor = System.Drawing.Color.White;
            this.btnNavDashboard.Location = new System.Drawing.Point(16, 135);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Size = new System.Drawing.Size(203, 40);
            this.btnNavDashboard.Text = "  Əsas Panel (Təhkimetmə)";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = false;

            this.btnNavItems.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnNavItems.FlatAppearance.BorderSize = 0;
            this.btnNavItems.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavItems.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavItems.ForeColor = System.Drawing.Color.White;
            this.btnNavItems.Location = new System.Drawing.Point(16, 185);
            this.btnNavItems.Name = "btnNavItems";
            this.btnNavItems.Size = new System.Drawing.Size(203, 40);
            this.btnNavItems.Text = "  İnventar Kataloqu";
            this.btnNavItems.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavItems.UseVisualStyleBackColor = false;
            this.btnNavItems.Click += new System.EventHandler(this.btnNavItems_Click);

            this.btnNavEmployees.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnNavEmployees.FlatAppearance.BorderSize = 0;
            this.btnNavEmployees.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavEmployees.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavEmployees.ForeColor = System.Drawing.Color.White;
            this.btnNavEmployees.Location = new System.Drawing.Point(16, 235);
            this.btnNavEmployees.Name = "btnNavEmployees";
            this.btnNavEmployees.Size = new System.Drawing.Size(203, 40);
            this.btnNavEmployees.Text = "  Əməkdaşlar";
            this.btnNavEmployees.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavEmployees.UseVisualStyleBackColor = false;
            this.btnNavEmployees.Click += new System.EventHandler(this.btnNavEmployees_Click);

            this.btnNavHistory.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnNavHistory.FlatAppearance.BorderSize = 0;
            this.btnNavHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavHistory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavHistory.ForeColor = System.Drawing.Color.White;
            this.btnNavHistory.Location = new System.Drawing.Point(16, 285);
            this.btnNavHistory.Name = "btnNavHistory";
            this.btnNavHistory.Size = new System.Drawing.Size(203, 40);
            this.btnNavHistory.Text = "  Hərəkət Tarixçəsi";
            this.btnNavHistory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavHistory.UseVisualStyleBackColor = false;
            this.btnNavHistory.Click += new System.EventHandler(this.btnNavHistory_Click);

            this.btnNavAdmin.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnNavAdmin.FlatAppearance.BorderSize = 0;
            this.btnNavAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavAdmin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavAdmin.ForeColor = System.Drawing.Color.White;
            this.btnNavAdmin.Location = new System.Drawing.Point(16, 335);
            this.btnNavAdmin.Name = "btnNavAdmin";
            this.btnNavAdmin.Size = new System.Drawing.Size(203, 40);
            this.btnNavAdmin.Text = "  Admin Paneli";
            this.btnNavAdmin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavAdmin.UseVisualStyleBackColor = false;
            this.btnNavAdmin.Click += new System.EventHandler(this.btnNavAdmin_Click);

            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(16, 615);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(203, 38);
            this.btnLogout.Text = "Çıxış Et";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            this.pnlSidebar.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblLogo, this.lblUserBadge, this.btnNavDashboard, this.btnNavItems,
                this.btnNavEmployees, this.btnNavHistory, this.btnNavAdmin, this.btnLogout
            });

            // Header
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Location = new System.Drawing.Point(235, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(965, 62);

            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblPageTitle.Location = new System.Drawing.Point(24, 16);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(550, 30);
            this.lblPageTitle.Text = "İnventar Təhkimetmə və Nəzarət Paneli";
            this.pnlHeader.Controls.Add(this.lblPageTitle);

            // KPI Card 1: Total Items
            this.cardTotalItems.BackColor = System.Drawing.Color.White;
            this.cardTotalItems.Location = new System.Drawing.Point(259, 80);
            this.cardTotalItems.Name = "cardTotalItems";
            this.cardTotalItems.Size = new System.Drawing.Size(222, 88);

            this.lblTotalTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblTotalTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTotalTitle.Location = new System.Drawing.Point(14, 14);
            this.lblTotalTitle.Name = "lblTotalTitle";
            this.lblTotalTitle.Size = new System.Drawing.Size(195, 18);
            this.lblTotalTitle.Text = "ÜMUMİ İNVENTAR";

            this.lblTotalItemsValue.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTotalItemsValue.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTotalItemsValue.Location = new System.Drawing.Point(14, 40);
            this.lblTotalItemsValue.Name = "lblTotalItemsValue";
            this.lblTotalItemsValue.Size = new System.Drawing.Size(195, 34);
            this.lblTotalItemsValue.Text = "0 ədəd";

            this.cardTotalItems.Controls.Add(this.lblTotalTitle);
            this.cardTotalItems.Controls.Add(this.lblTotalItemsValue);

            // KPI Card 2: Available Items
            this.cardAvailableItems.BackColor = System.Drawing.Color.White;
            this.cardAvailableItems.Location = new System.Drawing.Point(496, 80);
            this.cardAvailableItems.Name = "cardAvailableItems";
            this.cardAvailableItems.Size = new System.Drawing.Size(222, 88);

            this.lblAvailTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblAvailTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblAvailTitle.Location = new System.Drawing.Point(14, 14);
            this.lblAvailTitle.Name = "lblAvailTitle";
            this.lblAvailTitle.Size = new System.Drawing.Size(195, 18);
            this.lblAvailTitle.Text = "ANBARDA BOŞ";

            this.lblAvailableItemsValue.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblAvailableItemsValue.ForeColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.lblAvailableItemsValue.Location = new System.Drawing.Point(14, 40);
            this.lblAvailableItemsValue.Name = "lblAvailableItemsValue";
            this.lblAvailableItemsValue.Size = new System.Drawing.Size(195, 34);
            this.lblAvailableItemsValue.Text = "0 ədəd";

            this.cardAvailableItems.Controls.Add(this.lblAvailTitle);
            this.cardAvailableItems.Controls.Add(this.lblAvailableItemsValue);

            // KPI Card 3: Active Loans
            this.cardActiveLoans.BackColor = System.Drawing.Color.White;
            this.cardActiveLoans.Location = new System.Drawing.Point(733, 80);
            this.cardActiveLoans.Name = "cardActiveLoans";
            this.cardActiveLoans.Size = new System.Drawing.Size(222, 88);

            this.lblLoansTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblLoansTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblLoansTitle.Location = new System.Drawing.Point(14, 14);
            this.lblLoansTitle.Name = "lblLoansTitle";
            this.lblLoansTitle.Size = new System.Drawing.Size(195, 18);
            this.lblLoansTitle.Text = "İSTİFADƏDƏ OLAN";

            this.lblActiveLoansValue.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblActiveLoansValue.ForeColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.lblActiveLoansValue.Location = new System.Drawing.Point(14, 40);
            this.lblActiveLoansValue.Name = "lblActiveLoansValue";
            this.lblActiveLoansValue.Size = new System.Drawing.Size(195, 34);
            this.lblActiveLoansValue.Text = "0 aktiv";

            this.cardActiveLoans.Controls.Add(this.lblLoansTitle);
            this.cardActiveLoans.Controls.Add(this.lblActiveLoansValue);

            // KPI Card 4: Quota
            this.cardQuota.BackColor = System.Drawing.Color.White;
            this.cardQuota.Location = new System.Drawing.Point(970, 80);
            this.cardQuota.Name = "cardQuota";
            this.cardQuota.Size = new System.Drawing.Size(222, 88);

            this.lblQuotaTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblQuotaTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblQuotaTitle.Location = new System.Drawing.Point(14, 14);
            this.lblQuotaTitle.Name = "lblQuotaTitle";
            this.lblQuotaTitle.Size = new System.Drawing.Size(195, 18);
            this.lblQuotaTitle.Text = "SEÇİLMİŞ ƏMƏKDAŞ LİMİTİ";

            this.lblEmployeeQuotaValue.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblEmployeeQuotaValue.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblEmployeeQuotaValue.Location = new System.Drawing.Point(14, 40);
            this.lblEmployeeQuotaValue.Name = "lblEmployeeQuotaValue";
            this.lblEmployeeQuotaValue.Size = new System.Drawing.Size(195, 34);
            this.lblEmployeeQuotaValue.Text = "0 / 3";

            this.cardQuota.Controls.Add(this.lblQuotaTitle);
            this.cardQuota.Controls.Add(this.lblEmployeeQuotaValue);

            // Action Box
            this.pnlActionBox.BackColor = System.Drawing.Color.White;
            this.pnlActionBox.Location = new System.Drawing.Point(259, 185);
            this.pnlActionBox.Name = "pnlActionBox";
            this.pnlActionBox.Size = new System.Drawing.Size(917, 105);

            this.lblSelectItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSelectItem.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSelectItem.Location = new System.Drawing.Point(18, 15);
            this.lblSelectItem.Name = "lblSelectItem";
            this.lblSelectItem.Size = new System.Drawing.Size(220, 20);
            this.lblSelectItem.Text = "İnventar Seçin (Ad və Seriya №):";

            this.cmbItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbItem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbItem.Location = new System.Drawing.Point(18, 42);
            this.cmbItem.Name = "cmbItem";
            this.cmbItem.Size = new System.Drawing.Size(270, 26);

            this.lblSelectEmp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSelectEmp.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSelectEmp.Location = new System.Drawing.Point(305, 15);
            this.lblSelectEmp.Name = "lblSelectEmp";
            this.lblSelectEmp.Size = new System.Drawing.Size(220, 20);
            this.lblSelectEmp.Text = "Əməkdaş Seçin:";

            this.cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmployee.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbEmployee.Location = new System.Drawing.Point(305, 42);
            this.cmbEmployee.Name = "cmbEmployee";
            this.cmbEmployee.Size = new System.Drawing.Size(250, 26);
            this.cmbEmployee.SelectedIndexChanged += new System.EventHandler(this.cmbEmployee_SelectedIndexChanged);

            // Action Buttons
            this.btnAssign.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnAssign.FlatAppearance.BorderSize = 0;
            this.btnAssign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssign.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAssign.ForeColor = System.Drawing.Color.White;
            this.btnAssign.Location = new System.Drawing.Point(572, 38);
            this.btnAssign.Name = "btnAssign";
            this.btnAssign.Size = new System.Drawing.Size(125, 34);
            this.btnAssign.Text = "Təhkim Et";
            this.btnAssign.UseVisualStyleBackColor = false;
            this.btnAssign.Click += new System.EventHandler(this.btnAssign_Click);

            this.btnReturn.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnReturn.FlatAppearance.BorderSize = 0;
            this.btnReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturn.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnReturn.ForeColor = System.Drawing.Color.White;
            this.btnReturn.Location = new System.Drawing.Point(707, 38);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(115, 34);
            this.btnReturn.Text = "Təhvil Al";
            this.btnReturn.UseVisualStyleBackColor = false;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);

            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(832, 38);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(68, 34);
            this.btnRefresh.Text = "Yenilə";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.pnlActionBox.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblSelectItem, this.cmbItem, this.lblSelectEmp, this.cmbEmployee,
                this.btnAssign, this.btnReturn, this.btnRefresh
            });

            // Grid
            this.dgvAssignments.Location = new System.Drawing.Point(259, 308);
            this.dgvAssignments.Name = "dgvAssignments";
            this.dgvAssignments.Size = new System.Drawing.Size(917, 350);
            this.dgvAssignments.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvAssignments_CellFormatting);

            // Form
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1200, 680);
            this.Controls.Add(this.dgvAssignments);
            this.Controls.Add(this.pnlActionBox);
            this.Controls.Add(this.cardQuota);
            this.Controls.Add(this.cardActiveLoans);
            this.Controls.Add(this.cardAvailableItems);
            this.Controls.Add(this.cardTotalItems);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "InventarApp — Korporativ İnventar İdarəetmə Sistemi";
            this.Load += new System.EventHandler(this.MainDashboardForm_Load);

            this.pnlSidebar.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.cardTotalItems.ResumeLayout(false);
            this.cardAvailableItems.ResumeLayout(false);
            this.cardActiveLoans.ResumeLayout(false);
            this.cardQuota.ResumeLayout(false);
            this.pnlActionBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssignments)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
