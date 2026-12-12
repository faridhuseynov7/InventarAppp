using System;
using System.Windows.Forms;
using InventarApp.Business;
using InventarApp.DataAccess;
using InventarApp.Entities;

namespace InventarApp.Forms
{
    public partial class AdminPanelForm : Form
    {
        private readonly ICategoryRepository _catRepo = new CategoryRepository();
        private readonly IUserRepository _userRepo = new UserRepository();
        private readonly InventoryManagementService _service = new InventoryManagementService();

        public AdminPanelForm()
        {
            InitializeComponent();
            UiTheme.StyleGrid(dgvCategories);
            UiTheme.StyleGrid(dgvUsers);
        }

        private void AdminPanelForm_Load(object sender, EventArgs e)
        {
            cmbRole.Items.AddRange(new object[] { "Admin", "Operator" });
            cmbRole.SelectedIndex = 1;
            LoadCategories();
            LoadUsers();
        }

        private void LoadCategories()
        {
            dgvCategories.DataSource = null;
            dgvCategories.DataSource = _catRepo.GetAll();
            if (dgvCategories.Columns["CategoryId"] != null) { dgvCategories.Columns["CategoryId"].HeaderText = "ID"; dgvCategories.Columns["CategoryId"].FillWeight = 35; }
            if (dgvCategories.Columns["CategoryName"] != null) dgvCategories.Columns["CategoryName"].HeaderText = "Kateqoriya Adı";
        }

        private void LoadUsers()
        {
            dgvUsers.DataSource = null;
            dgvUsers.DataSource = _userRepo.GetAll();
            if (dgvUsers.Columns["UserId"] != null) { dgvUsers.Columns["UserId"].HeaderText = "ID"; dgvUsers.Columns["UserId"].FillWeight = 35; }
            if (dgvUsers.Columns["Username"] != null) dgvUsers.Columns["Username"].HeaderText = "İstifadəçi Adı";
            if (dgvUsers.Columns["FullName"] != null) dgvUsers.Columns["FullName"].HeaderText = "Ad Soyad";
            if (dgvUsers.Columns["Role"] != null) dgvUsers.Columns["Role"].HeaderText = "Rol";
            if (dgvUsers.Columns["PasswordHash"] != null) dgvUsers.Columns["PasswordHash"].Visible = false;
        }

        private void btnAddCat_Click(object sender, EventArgs e)
        {
            string name = txtCategoryName.Text.Trim();
            if (string.IsNullOrEmpty(name)) return;
            try
            {
                _catRepo.Add(name);
                txtCategoryName.Clear();
                LoadCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kateqoriya əlavə edilmədi (təkrarlana bilməz):\n" + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteCat_Click(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvCategories.CurrentRow.Cells["CategoryId"].Value);
            try
            {
                _catRepo.Delete(id);
                LoadCategories();
            }
            catch
            {
                MessageBox.Show("Bu kateqoriyaya aid avadanlıqlar mövcud olduğu üçün silinə bilməz!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            try
            {
                var user = new User
                {
                    Username = txtUsername.Text.Trim(),
                    PasswordHash = txtPassword.Text.Trim(),
                    FullName = txtFullName.Text.Trim(),
                    Role = cmbRole.SelectedItem.ToString()
                };
                _service.CreateUser(user);
                txtUsername.Clear();
                txtPassword.Clear();
                txtFullName.Clear();
                LoadUsers();
                MessageBox.Show("Yeni sistem istifadəçisi yaradıldı!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserId"].Value);
            if (SessionContext.CurrentUser != null && SessionContext.CurrentUser.UserId == id)
            {
                MessageBox.Show("Hazırda daxil olduğunuz hesabı silə bilməzsiniz!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _userRepo.Delete(id);
            LoadUsers();
        }
    }
}
