using System;
using System.Windows.Forms;
using InventarApp.Business;
using InventarApp.DataAccess;
using InventarApp.Entities;

namespace InventarApp.Forms
{
    public partial class EmployeesManagementForm : Form
    {
        private readonly IEmployeeRepository _empRepo = new EmployeeRepository();
        private readonly InventoryManagementService _service = new InventoryManagementService();
        private int _selectedId = 0;

        public EmployeesManagementForm()
        {
            InitializeComponent();
            UiTheme.StyleGrid(dgvEmployees);
        }

        private void EmployeesManagementForm_Load(object sender, EventArgs e) => LoadEmployees();

        private void LoadEmployees(string keyword = "")
        {
            dgvEmployees.DataSource = null;
            dgvEmployees.DataSource = string.IsNullOrWhiteSpace(keyword) ? _empRepo.GetAll() : _empRepo.Search(keyword);

            if (dgvEmployees.Columns["DisplayText"] != null) dgvEmployees.Columns["DisplayText"].Visible = false;
            if (dgvEmployees.Columns["EmployeeId"] != null) { dgvEmployees.Columns["EmployeeId"].HeaderText = "ID"; dgvEmployees.Columns["EmployeeId"].FillWeight = 35; }
            if (dgvEmployees.Columns["FullName"] != null) dgvEmployees.Columns["FullName"].HeaderText = "Ad Soyad";
            if (dgvEmployees.Columns["Department"] != null) dgvEmployees.Columns["Department"].HeaderText = "Şöbə";
            if (dgvEmployees.Columns["Email"] != null) dgvEmployees.Columns["Email"].HeaderText = "E-poçt";
            if (dgvEmployees.Columns["ActiveItemCount"] != null) { dgvEmployees.Columns["ActiveItemCount"].HeaderText = "Aktiv İnventar (Maks 3)"; dgvEmployees.Columns["ActiveItemCount"].FillWeight = 75; }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var emp = new Employee
                {
                    FullName = txtFullName.Text.Trim(),
                    Department = txtDepartment.Text.Trim(),
                    Email = txtEmail.Text.Trim()
                };
                _service.SaveEmployee(emp, true);
                MessageBox.Show("Əməkdaş əlavə edildi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadEmployees();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta (E-poçt unikal olmalıdır):\n" + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Yeniləmək üçün cədvəldən əməkdaş seçin.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var emp = new Employee
                {
                    EmployeeId = _selectedId,
                    FullName = txtFullName.Text.Trim(),
                    Department = txtDepartment.Text.Trim(),
                    Email = txtEmail.Text.Trim()
                };
                _service.SaveEmployee(emp, false);
                MessageBox.Show("Əməkdaş məlumatları yeniləndi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadEmployees();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) return;
            if (MessageBox.Show("Əməkdaşı silmək istədiyinizə əminsiniz?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _empRepo.Delete(_selectedId);
                    ClearFields();
                    LoadEmployees();
                }
                catch
                {
                    MessageBox.Show("Əməkdaşın təhkimetmə tarixçəsi olduğu üçün silinə bilməz!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvEmployees.Rows[e.RowIndex].DataBoundItem is Employee selected)
            {
                _selectedId = selected.EmployeeId;
                txtFullName.Text = selected.FullName;
                txtDepartment.Text = selected.Department;
                txtEmail.Text = selected.Email;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => LoadEmployees(txtSearch.Text.Trim());
        private void btnClear_Click(object sender, EventArgs e) => ClearFields();

        private void ClearFields()
        {
            _selectedId = 0;
            txtFullName.Clear();
            txtDepartment.Clear();
            txtEmail.Clear();
        }
    }
}
