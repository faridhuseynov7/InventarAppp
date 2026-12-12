namespace InventarApp.Forms
{
    partial class AdminPanelForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox grpCategories;
        private System.Windows.Forms.TextBox txtCategoryName;
        private System.Windows.Forms.Button btnAddCat;
        private System.Windows.Forms.Button btnDeleteCat;
        private System.Windows.Forms.DataGridView dgvCategories;
        private System.Windows.Forms.GroupBox grpUsers;
        private System.Windows.Forms.Label lblFull;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.Button btnDeleteUser;
        private System.Windows.Forms.DataGridView dgvUsers;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpCategories = new System.Windows.Forms.GroupBox();
            this.txtCategoryName = new System.Windows.Forms.TextBox();
            this.btnAddCat = new System.Windows.Forms.Button();
            this.btnDeleteCat = new System.Windows.Forms.Button();
            this.dgvCategories = new System.Windows.Forms.DataGridView();
            this.grpUsers = new System.Windows.Forms.GroupBox();
            this.lblFull = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.btnDeleteUser = new System.Windows.Forms.Button();
            this.dgvUsers = new System.Windows.Forms.DataGridView();

            this.grpCategories.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).BeginInit();
            this.grpUsers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.SuspendLayout();

            this.grpCategories.BackColor = System.Drawing.Color.White;
            this.grpCategories.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpCategories.Location = new System.Drawing.Point(16, 16);
            this.grpCategories.Size = new System.Drawing.Size(350, 480);
            this.grpCategories.Text = "İnventar Kateqoriyaları";

            this.txtCategoryName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCategoryName.Location = new System.Drawing.Point(15, 32);
            this.txtCategoryName.Size = new System.Drawing.Size(205, 25);

            this.btnAddCat.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnAddCat.FlatAppearance.BorderSize = 0;
            this.btnAddCat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddCat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddCat.ForeColor = System.Drawing.Color.White;
            this.btnAddCat.Location = new System.Drawing.Point(228, 31);
            this.btnAddCat.Size = new System.Drawing.Size(106, 27);
            this.btnAddCat.Text = "Əlavə Et";
            this.btnAddCat.UseVisualStyleBackColor = false;
            this.btnAddCat.Click += new System.EventHandler(this.btnAddCat_Click);

            this.dgvCategories.Location = new System.Drawing.Point(15, 70);
            this.dgvCategories.Size = new System.Drawing.Size(319, 345);

            this.btnDeleteCat.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnDeleteCat.FlatAppearance.BorderSize = 0;
            this.btnDeleteCat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteCat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDeleteCat.ForeColor = System.Drawing.Color.White;
            this.btnDeleteCat.Location = new System.Drawing.Point(15, 428);
            this.btnDeleteCat.Size = new System.Drawing.Size(319, 36);
            this.btnDeleteCat.Text = "Seçilmiş Kateqoriyanı Sil";
            this.btnDeleteCat.UseVisualStyleBackColor = false;
            this.btnDeleteCat.Click += new System.EventHandler(this.btnDeleteCat_Click);

            this.grpCategories.Controls.AddRange(new System.Windows.Forms.Control[] {
                txtCategoryName, btnAddCat, dgvCategories, btnDeleteCat
            });

            this.grpUsers.BackColor = System.Drawing.Color.White;
            this.grpUsers.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpUsers.Location = new System.Drawing.Point(382, 16);
            this.grpUsers.Size = new System.Drawing.Size(565, 480);
            this.grpUsers.Text = "Sistem İstifadəçiləri və Rol İdarəetməsi";

            this.lblFull.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblFull.Location = new System.Drawing.Point(15, 30);
            this.lblFull.Size = new System.Drawing.Size(140, 18);
            this.lblFull.Text = "Ad Soyad:";

            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtFullName.Location = new System.Drawing.Point(15, 50);
            this.txtFullName.Size = new System.Drawing.Size(165, 24);

            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblUser.Location = new System.Drawing.Point(190, 30);
            this.lblUser.Size = new System.Drawing.Size(110, 18);
            this.lblUser.Text = "İstifadəçi Adı:";

            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtUsername.Location = new System.Drawing.Point(190, 50);
            this.txtUsername.Size = new System.Drawing.Size(115, 24);

            this.lblPass.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPass.Location = new System.Drawing.Point(315, 30);
            this.lblPass.Size = new System.Drawing.Size(95, 18);
            this.lblPass.Text = "Şifrə:";

            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPassword.Location = new System.Drawing.Point(315, 50);
            this.txtPassword.Size = new System.Drawing.Size(100, 24);

            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRole.Location = new System.Drawing.Point(425, 30);
            this.lblRole.Size = new System.Drawing.Size(100, 18);
            this.lblRole.Text = "Rol:";

            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbRole.Location = new System.Drawing.Point(425, 50);
            this.cmbRole.Size = new System.Drawing.Size(125, 24);

            this.btnAddUser.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnAddUser.FlatAppearance.BorderSize = 0;
            this.btnAddUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddUser.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddUser.ForeColor = System.Drawing.Color.White;
            this.btnAddUser.Location = new System.Drawing.Point(15, 86);
            this.btnAddUser.Size = new System.Drawing.Size(535, 32);
            this.btnAddUser.Text = "Yeni Sistem İstifadəçisi Yarat";
            this.btnAddUser.UseVisualStyleBackColor = false;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);

            this.dgvUsers.Location = new System.Drawing.Point(15, 128);
            this.dgvUsers.Size = new System.Drawing.Size(535, 287);

            this.btnDeleteUser.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnDeleteUser.FlatAppearance.BorderSize = 0;
            this.btnDeleteUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteUser.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDeleteUser.ForeColor = System.Drawing.Color.White;
            this.btnDeleteUser.Location = new System.Drawing.Point(15, 428);
            this.btnDeleteUser.Size = new System.Drawing.Size(535, 36);
            this.btnDeleteUser.Text = "Seçilmiş İstifadəçini Sil";
            this.btnDeleteUser.UseVisualStyleBackColor = false;
            this.btnDeleteUser.Click += new System.EventHandler(this.btnDeleteUser_Click);

            this.grpUsers.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblFull, txtFullName, lblUser, txtUsername, lblPass, txtPassword,
                lblRole, cmbRole, btnAddUser, dgvUsers, btnDeleteUser
            });

            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(963, 512);
            this.Controls.Add(this.grpUsers);
            this.Controls.Add(this.grpCategories);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "AdminPanelForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Admin Paneli — Kateqoriya və İstifadəçi İdarəetməsi";
            this.Load += new System.EventHandler(this.AdminPanelForm_Load);

            this.grpCategories.ResumeLayout(false);
            this.grpCategories.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).EndInit();
            this.grpUsers.ResumeLayout(false);
            this.grpUsers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
