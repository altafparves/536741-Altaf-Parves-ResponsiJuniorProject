using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace ResponsiJunproAL
{
    public partial class Form1 : Form
    {
        private readonly Database _db = new Database();
        private List<Project> _projects = new List<Project>();
        private List<Developer> _developers = new List<Developer>();
        private int _selectedDevId = -1;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Fulltime");
            cmbStatus.Items.Add("Freelance");
            LoadData();
            ClearForm();
        }

        private void LoadData()
        {
            _projects = _db.GetProjects();
            _developers = _db.GetDevelopers();

            cmbProject.DataSource = null;
            cmbProject.DisplayMember = "ProjectName";
            cmbProject.ValueMember = "IdProject";
            cmbProject.DataSource = _projects;

            DataTable dtDev = new DataTable();
            dtDev.Columns.Add("ID", typeof(int));
            dtDev.Columns.Add("IdProject", typeof(int));
            dtDev.Columns.Add("Name", typeof(string));
            dtDev.Columns.Add("Project", typeof(string));
            dtDev.Columns.Add("Status", typeof(string));
            dtDev.Columns.Add("Features", typeof(int));
            dtDev.Columns.Add("Bug", typeof(int));
            dtDev.Columns.Add("SCORE", typeof(string));
            dtDev.Columns.Add("TOTAL SALARY", typeof(string));

            foreach (Developer d in _developers)
            {
                dtDev.Rows.Add(
                    d.IdDev,
                    d.IdProject,
                    d.DevName,
                    d.ProjectName,
                    d.ContractStatus,
                    d.FeaturesCompleted,
                    d.BugCount,
                    d.CalculateScore().ToString("0.##"),
                    d.CalculateTotalSalary().ToString("N0")
                );
            }

            dgvPerforma.DataSource = dtDev;
            if (dgvPerforma.Columns["ID"] != null) dgvPerforma.Columns["ID"].Visible = false;
            if (dgvPerforma.Columns["IdProject"] != null) dgvPerforma.Columns["IdProject"].Visible = false;

            dgvProyek.DataSource = null;
            dgvProyek.DataSource = _projects;
        }

        private bool IsWithinBudget(int idProject, string status, int features, int bugs, int excludeDevId)
        {
            Project proj = _projects.FirstOrDefault(p => p.IdProject == idProject);
            if (proj == null) return false;

            decimal currentUsed = _developers
                .Where(d => d.IdProject == idProject && d.IdDev != excludeDevId)
                .Sum(d => d.CalculateTotalSalary());

            Developer candidate = Developer.Create(0, idProject, proj.ProjectName, "temp", status, features, bugs);
            decimal newTotal = currentUsed + candidate.CalculateTotalSalary();

            if (newTotal > proj.Budget)
            {
                MessageBox.Show("Budget exceeded! Used + New: Rp" + newTotal.ToString("N0") + " / Budget: Rp" + proj.Budget.ToString("N0"), "Budget Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private bool ValidateInput(out int idProject, out string name, out string status, out int features, out int bugs)
        {
            idProject = 0;
            name = txtDevName.Text.Trim();
            status = cmbStatus.SelectedItem != null ? cmbStatus.SelectedItem.ToString() : "";
            features = 0;
            bugs = 0;

            if (string.IsNullOrEmpty(name) || cmbProject.SelectedValue == null || string.IsNullOrEmpty(status))
            {
                MessageBox.Show("Complete all fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(txtFeatures.Text, out features) || features < 0 || !int.TryParse(txtBugs.Text, out bugs) || bugs < 0)
            {
                MessageBox.Show("Features and Bugs must be non-negative integers.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            idProject = Convert.ToInt32(cmbProject.SelectedValue);
            return true;
        }

        private void ClearForm()
        {
            _selectedDevId = -1;
            txtDevName.Clear();
            txtFeatures.Clear();
            txtBugs.Clear();
            if (cmbProject.Items.Count > 0) cmbProject.SelectedIndex = 0;
            if (cmbStatus.Items.Count > 0) cmbStatus.SelectedIndex = 0;
            dgvPerforma.ClearSelection();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            int idProject, features, bugs;
            string name, status;
            if (!ValidateInput(out idProject, out name, out status, out features, out bugs)) return;
            if (!IsWithinBudget(idProject, status, features, bugs, -1)) return;

            int res = _db.InsertDeveloper(idProject, name, status, features, bugs);
            if (res == 1)
            {
                LoadData();
                ClearForm();
                MessageBox.Show("Developer inserted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Insert failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedDevId < 0)
            {
                MessageBox.Show("Select a developer row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int idProject, features, bugs;
            string name, status;
            if (!ValidateInput(out idProject, out name, out status, out features, out bugs)) return;
            if (!IsWithinBudget(idProject, status, features, bugs, _selectedDevId)) return;

            int res = _db.UpdateDeveloper(_selectedDevId, idProject, name, status, features, bugs);
            if (res == 1)
            {
                LoadData();
                ClearForm();
                MessageBox.Show("Developer updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Update failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedDevId < 0)
            {
                MessageBox.Show("Select a developer row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete selected developer?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int res = _db.DeleteDeveloper(_selectedDevId);
                if (res == 1)
                {
                    LoadData();
                    ClearForm();
                    MessageBox.Show("Developer deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Delete failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvPerforma_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvPerforma.Rows[e.RowIndex];
            _selectedDevId = Convert.ToInt32(row.Cells["ID"].Value);
            cmbProject.SelectedValue = Convert.ToInt32(row.Cells["IdProject"].Value);
            txtDevName.Text = row.Cells["Name"].Value.ToString();
            cmbStatus.SelectedItem = row.Cells["Status"].Value.ToString();
            txtFeatures.Text = row.Cells["Features"].Value.ToString();
            txtBugs.Text = row.Cells["Bug"].Value.ToString();
        }
    }
}