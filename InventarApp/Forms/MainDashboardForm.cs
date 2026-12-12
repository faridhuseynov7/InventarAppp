using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using InventarApp.Business;
using InventarApp.DataAccess;
using InventarApp.Entities;

namespace InventarApp.Forms
{
    public partial class MainDashboardForm : Form
    {
        private readonly AssignmentService _assignmentService = new AssignmentService(
            new AssignmentRepository(),
            new ItemRepository(),
            new EmployeeRepository());

        private readonly IItemRepository _itemRepo = new ItemRepository();
        private readonly IEmployeeRepository _employeeRepo = new EmployeeRepository();
        private List<Item> _allItems = new List<Item>();

        public MainDashboardForm()
        {
            InitializeComponent();
            UiTheme.StyleGrid(dgvAssignments);
        }

        private void MainDashboardForm_Load(object sender, EventArgs e)
        {
            if (SessionContext.CurrentUser != null)
            {
                lblUserBadge.Text = $"{SessionContext.CurrentUser.FullName}\nRol: {SessionContext.CurrentUser.Role}";
                btnNavAdmin.Visible = SessionContext.IsAdmin;
            }
            LoadAllData();
        }

        private void LoadAllData()
        {
            try
            {
                _allItems = _itemRepo.GetAll();
                cmbItem.DataSource = _allItems;
                cmbItem.DisplayMember = "DisplayText";
                cmbItem.ValueMember = "ItemId";

                cmbEmployee.DataSource = _employeeRepo.GetAll();
                cmbEmployee.DisplayMember = "DisplayText";
                cmbEmployee.ValueMember = "EmployeeId";

                RefreshDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Baza ilə bağlantı xətası: " + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshDashboard()
        {
            _allItems = _itemRepo.GetAll();
            var assignments = _assignmentService.GetAllWithDetails();
            dgvAssignments.DataSource = assignments;

            if (dgvAssignments.Columns["ItemId"] != null) dgvAssignments.Columns["ItemId"].Visible = false;
            if (dgvAssignments.Columns["EmployeeId"] != null) dgvAssignments.Columns["EmployeeId"].Visible = false;

            if (dgvAssignments.Columns["AssignmentId"] != null) { dgvAssignments.Columns["AssignmentId"].HeaderText = "№"; dgvAssignments.Columns["AssignmentId"].FillWeight = 35; }
            if (dgvAssignments.Columns["ItemName"] != null) { dgvAssignments.Columns["ItemName"].HeaderText = "İnventar Adı"; dgvAssignments.Columns["ItemName"].FillWeight = 110; }
            if (dgvAssignments.Columns["SerialNumber"] != null) { dgvAssignments.Columns["SerialNumber"].HeaderText = "Seriya №"; dgvAssignments.Columns["SerialNumber"].FillWeight = 80; }
            if (dgvAssignments.Columns["EmployeeName"] != null) { dgvAssignments.Columns["EmployeeName"].HeaderText = "Əməkdaş"; dgvAssignments.Columns["EmployeeName"].FillWeight = 105; }
            if (dgvAssignments.Columns["AssignedDate"] != null) { dgvAssignments.Columns["AssignedDate"].HeaderText = "Verilmə Tarixi"; dgvAssignments.Columns["AssignedDate"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm"; dgvAssignments.Columns["AssignedDate"].FillWeight = 90; }
            if (dgvAssignments.Columns["ReturnDate"] != null) { dgvAssignments.Columns["ReturnDate"].HeaderText = "Qaytarılma Tarixi"; dgvAssignments.Columns["ReturnDate"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm"; dgvAssignments.Columns["ReturnDate"].FillWeight = 90; }
            if (dgvAssignments.Columns["Status"] != null) { dgvAssignments.Columns["Status"].HeaderText = "Status"; dgvAssignments.Columns["Status"].FillWeight = 85; }

            int totalActive = assignments.Count(a => a.ReturnDate == null);
            int availableCount = _allItems.Count - totalActive;

            lblTotalItemsValue.Text = $"{_allItems.Count} ədəd";
            lblAvailableItemsValue.Text = $"{availableCount} ədəd";
            lblActiveLoansValue.Text = $"{totalActive} aktiv";

            UpdateEmployeeQuotaCard();
        }

        private void UpdateEmployeeQuotaCard()
        {
            if (cmbEmployee.SelectedValue is int empId && empId > 0)
            {
                int count = _assignmentService.GetActiveCountByEmployee(empId);
                lblEmployeeQuotaValue.Text = $"{count} / 3 inventar";
                lblEmployeeQuotaValue.ForeColor = count >= 3
                    ? Color.FromArgb(220, 38, 38)
                    : Color.FromArgb(37, 99, 235);
            }
        }

        private void cmbEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            try { UpdateEmployeeQuotaCard(); } catch { }
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            try
            {
                int itemId = (int)(cmbItem.SelectedValue ?? 0);
                int employeeId = (int)(cmbEmployee.SelectedValue ?? 0);

                _assignmentService.AssignItem(itemId, employeeId);
                RefreshDashboard();
                MessageBox.Show("İnventar əməkdaşa uğurla təhvil verildi.", "Əməliyyat Uğurludur", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Qayda Xəbərdarlığı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta: " + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvAssignments.CurrentRow?.DataBoundItem is Assignment selected)
                {
                    if (selected.ReturnDate != null)
                    {
                        MessageBox.Show("Bu inventar artıq təhvil alınıb.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    _assignmentService.ReturnItem(selected.AssignmentId);
                    RefreshDashboard();
                    MessageBox.Show("İnventar geri təhvil alındı.", "Əməliyyat Uğurludur", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Zəhmət olmasa cədvəldən aktiv sətir seçin.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Qayda Xəbərdarlığı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadAllData();

        private void dgvAssignments_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvAssignments.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string status = e.Value.ToString();
                e.CellStyle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
                e.CellStyle.ForeColor = status.Contains("İstifadədədir")
                    ? Color.FromArgb(217, 119, 6)
                    : Color.FromArgb(5, 150, 105);
            }
        }

        private void btnNavItems_Click(object sender, EventArgs e)
        {
            using (var frm = new ItemsManagementForm()) frm.ShowDialog();
            LoadAllData();
        }

        private void btnNavEmployees_Click(object sender, EventArgs e)
        {
            using (var frm = new EmployeesManagementForm()) frm.ShowDialog();
            LoadAllData();
        }

        private void btnNavHistory_Click(object sender, EventArgs e)
        {
            using (var frm = new AssignmentHistoryForm()) frm.ShowDialog();
            RefreshDashboard();
        }

        private void btnNavAdmin_Click(object sender, EventArgs e)
        {
            if (!SessionContext.IsAdmin) return;
            using (var frm = new AdminPanelForm()) frm.ShowDialog();
            LoadAllData();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            SessionContext.CurrentUser = null;
            this.Hide();
            using (var login = new LoginForm()) login.ShowDialog();
            this.Close();
        }
    }
}
