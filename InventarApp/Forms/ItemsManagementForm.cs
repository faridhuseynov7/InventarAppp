using System;
using System.Windows.Forms;
using InventarApp.Business;
using InventarApp.DataAccess;
using InventarApp.Entities;

namespace InventarApp.Forms
{
    public partial class ItemsManagementForm : Form
    {
        private readonly IItemRepository _itemRepo = new ItemRepository();
        private readonly ICategoryRepository _catRepo = new CategoryRepository();
        private readonly InventoryManagementService _service = new InventoryManagementService();
        private int _selectedId = 0;

        public ItemsManagementForm()
        {
            InitializeComponent();
            UiTheme.StyleGrid(dgvItems);
        }

        private void ItemsManagementForm_Load(object sender, EventArgs e)
        {
            cmbCategory.DataSource = _catRepo.GetAll();
            cmbCategory.DisplayMember = "CategoryName";
            cmbCategory.ValueMember = "CategoryId";
            LoadItems();
        }

        private void LoadItems(string keyword = "")
        {
            dgvItems.DataSource = null;
            dgvItems.DataSource = string.IsNullOrWhiteSpace(keyword) ? _itemRepo.GetAll() : _itemRepo.Search(keyword);

            if (dgvItems.Columns["CategoryId"] != null) dgvItems.Columns["CategoryId"].Visible = false;
            if (dgvItems.Columns["DisplayText"] != null) dgvItems.Columns["DisplayText"].Visible = false;

            if (dgvItems.Columns["ItemId"] != null) { dgvItems.Columns["ItemId"].HeaderText = "ID"; dgvItems.Columns["ItemId"].FillWeight = 35; }
            if (dgvItems.Columns["ItemName"] != null) dgvItems.Columns["ItemName"].HeaderText = "Avadanlıq Adı";
            if (dgvItems.Columns["SerialNumber"] != null) dgvItems.Columns["SerialNumber"].HeaderText = "Seriya №";
            if (dgvItems.Columns["CategoryName"] != null) dgvItems.Columns["CategoryName"].HeaderText = "Kateqoriya";
            if (dgvItems.Columns["PurchaseDate"] != null) { dgvItems.Columns["PurchaseDate"].HeaderText = "Alınma Tarixi"; dgvItems.Columns["PurchaseDate"].DefaultCellStyle.Format = "dd.MM.yyyy"; }
            if (dgvItems.Columns["AvailabilityStatus"] != null) dgvItems.Columns["AvailabilityStatus"].HeaderText = "Cari Vəziyyət";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var item = new Item
                {
                    ItemName = txtItemName.Text.Trim(),
                    SerialNumber = txtSerialNumber.Text.Trim().ToUpper(),
                    CategoryId = Convert.ToInt32(cmbCategory.SelectedValue),
                    PurchaseDate = dtpPurchaseDate.Value
                };
                _service.SaveItem(item, true);
                MessageBox.Show("Yeni inventar bazaya əlavə edildi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadItems();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta (Seriya nömrəsi unikal olmalıdır):\n" + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Yeniləmək üçün cədvəldən inventar seçin.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var item = new Item
                {
                    ItemId = _selectedId,
                    ItemName = txtItemName.Text.Trim(),
                    SerialNumber = txtSerialNumber.Text.Trim().ToUpper(),
                    CategoryId = Convert.ToInt32(cmbCategory.SelectedValue),
                    PurchaseDate = dtpPurchaseDate.Value
                };
                _service.SaveItem(item, false);
                MessageBox.Show("İnventar məlumatları yeniləndi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadItems();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) return;
            if (MessageBox.Show("Seçilmiş inventarı silmək istədiyinizə əminsiniz?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _itemRepo.Delete(_selectedId);
                    ClearFields();
                    LoadItems();
                }
                catch
                {
                    MessageBox.Show("Bu inventarın təhkimetmə tarixçəsi olduğu üçün silinə bilməz!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvItems.Rows[e.RowIndex].DataBoundItem is Item selected)
            {
                _selectedId = selected.ItemId;
                txtItemName.Text = selected.ItemName;
                txtSerialNumber.Text = selected.SerialNumber;
                cmbCategory.SelectedValue = selected.CategoryId;
                if (selected.PurchaseDate.HasValue) dtpPurchaseDate.Value = selected.PurchaseDate.Value;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => LoadItems(txtSearch.Text.Trim());
        private void btnClear_Click(object sender, EventArgs e) => ClearFields();

        private void ClearFields()
        {
            _selectedId = 0;
            txtItemName.Clear();
            txtSerialNumber.Clear();
            dtpPurchaseDate.Value = DateTime.Now;
        }
    }
}
