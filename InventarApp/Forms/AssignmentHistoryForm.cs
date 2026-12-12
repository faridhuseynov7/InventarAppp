using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;
using InventarApp.DataAccess;
using InventarApp.Entities;

namespace InventarApp.Forms
{
    public partial class AssignmentHistoryForm : Form
    {
        private readonly IAssignmentRepository _repo = new AssignmentRepository();
        private List<Assignment> _currentList = new List<Assignment>();

        public AssignmentHistoryForm()
        {
            InitializeComponent();
            UiTheme.StyleGrid(dgvHistory);
        }

        private void AssignmentHistoryForm_Load(object sender, EventArgs e)
        {
            cmbStatus.Items.AddRange(new object[] { "Hamısı", "İstifadədədir", "Təhvil verilib" });
            cmbStatus.SelectedIndex = 0;
            LoadHistory();
        }

        private void LoadHistory()
        {
            string status = cmbStatus.SelectedItem?.ToString() ?? "Hamısı";
            string kw = txtSearch.Text.Trim();
            _currentList = _repo.GetFiltered(status, kw);

            dgvHistory.DataSource = null;
            dgvHistory.DataSource = _currentList;

            if (dgvHistory.Columns["ItemId"] != null) dgvHistory.Columns["ItemId"].Visible = false;
            if (dgvHistory.Columns["EmployeeId"] != null) dgvHistory.Columns["EmployeeId"].Visible = false;

            if (dgvHistory.Columns["AssignmentId"] != null) { dgvHistory.Columns["AssignmentId"].HeaderText = "№"; dgvHistory.Columns["AssignmentId"].FillWeight = 35; }
            if (dgvHistory.Columns["ItemName"] != null) dgvHistory.Columns["ItemName"].HeaderText = "İnventar";
            if (dgvHistory.Columns["SerialNumber"] != null) dgvHistory.Columns["SerialNumber"].HeaderText = "Seriya №";
            if (dgvHistory.Columns["EmployeeName"] != null) dgvHistory.Columns["EmployeeName"].HeaderText = "Əməkdaş";
            if (dgvHistory.Columns["AssignedDate"] != null) { dgvHistory.Columns["AssignedDate"].HeaderText = "Verilmə Tarixi"; dgvHistory.Columns["AssignedDate"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm"; }
            if (dgvHistory.Columns["ReturnDate"] != null) { dgvHistory.Columns["ReturnDate"].HeaderText = "Qaytarılma Tarixi"; dgvHistory.Columns["ReturnDate"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm"; }
            if (dgvHistory.Columns["Status"] != null) dgvHistory.Columns["Status"].HeaderText = "Status";

            lblSummary.Text = $"Tapılan əməliyyat sayı: {_currentList.Count}";
        }

        private void FilterChanged(object sender, EventArgs e) => LoadHistory();

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (_currentList.Count == 0) return;
            using (var sfd = new SaveFileDialog { Filter = "CSV Faylı (*.csv)|*.csv", FileName = $"Inventar_Hesabat_{DateTime.Now:yyyyMMdd}.csv" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("ID;Inventar;SeriyaNomresi;Emekdas;VerilmeTarixi;QaytarilmaTarixi;Status");
                    foreach (var a in _currentList)
                    {
                        sb.AppendLine($"{a.AssignmentId};{a.ItemName};{a.SerialNumber};{a.EmployeeName};{a.AssignedDate:dd.MM.yyyy HH:mm};{a.ReturnDate?.ToString("dd.MM.yyyy HH:mm") ?? "-"};{a.Status}");
                    }
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Hesabat uğurla CSV formatında yadda saxlanıldı!", "İxrac Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
