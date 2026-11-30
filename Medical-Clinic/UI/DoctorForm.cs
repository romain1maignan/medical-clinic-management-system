using Medical_Clinic.BLL.DTO;
using Medical_Clinic.BLL.SERVICES;
using System;
using System.Windows.Forms;

namespace Medical_Clinic.UI
{
    public partial class DoctorForm : Form
    {
        private readonly DoctorService _doctorService = new DoctorService();
        private UserDTO loggedUser;

        public DoctorForm(UserDTO user)
        {
            InitializeComponent();
            loggedUser = user;
        }

        // =========================
        // FORM LOAD
        // =========================
        private void DoctorForm_Load(object sender, EventArgs e)
        {
            LoadDoctors();
            ApplyRoleRestrictions();
        }

        // =========================
        // ROLE CONTROL
        // =========================
        private void ApplyRoleRestrictions()
        {
            if (loggedUser.Role == "Doctor")
            {
                btnAdd.Enabled = false;
                btnDelete.Enabled = false;
                btnUpdate.Enabled = true;
            }

            if (loggedUser.Role == "Admin")
            {
                btnAdd.Enabled = true;
                btnDelete.Enabled = true;
                btnUpdate.Enabled = true;
            }
        }

        // =========================
        // LOAD / REFRESH GRID
        // =========================
        private void LoadDoctors()
        {
            try
            {
                dgvDoctors.DataSource = null;
                dgvDoctors.AutoGenerateColumns = true;
                dgvDoctors.DataSource = _doctorService.GetAllDTO();
                dgvDoctors.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading doctors:\n" + ex.Message,
                    "LOAD ERROR",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================
        // REFRESH
        // =========================
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDoctors();
            MessageBox.Show("Doctors list refreshed.", "SUCCESS");
        }

        // =========================
        // CLOSE
        // =========================
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // =========================
        // ADD
        // =========================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var dto = new DoctorDTO
                {
                    FullName = txtFullName.Text.Trim(),
                    Specialization = txtSpecialization.Text.Trim()
                };

                _doctorService.Add(dto);

                MessageBox.Show("Doctor added successfully.", "SUCCESS");

                ClearFields();
                LoadDoctors();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "ADD ERROR");
            }
        }

        // =========================
        // UPDATE
        // =========================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtId.Text))
                {
                    MessageBox.Show("Please select a doctor first.");
                    return;
                }

                var dto = new DoctorDTO
                {
                    DoctorId = int.Parse(txtId.Text),
                    FullName = txtFullName.Text.Trim(),
                    Specialization = txtSpecialization.Text.Trim()
                };

                _doctorService.Update(dto);

                MessageBox.Show("Doctor updated successfully.", "SUCCESS");

                ClearFields();
                LoadDoctors();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "UPDATE ERROR");
            }
        }

        // =========================
        // DELETE
        // =========================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtId.Text))
                {
                    MessageBox.Show("Please select a doctor first.");
                    return;
                }

                int id = int.Parse(txtId.Text);

                var confirm = MessageBox.Show(
                    "Are you sure you want to delete this doctor?",
                    "CONFIRM DELETE",
                    MessageBoxButtons.YesNo
                );

                if (confirm == DialogResult.Yes)
                {
                    _doctorService.Delete(id);

                    MessageBox.Show("Doctor deleted successfully.", "SUCCESS");

                    ClearFields();
                    LoadDoctors();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "DELETE ERROR");
            }
        }

        // =========================
        // GRID SELECTION
        // =========================
        private void dgvDoctors_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDoctors.SelectedRows.Count > 0)
            {
                txtId.Text = dgvDoctors.SelectedRows[0].Cells["DoctorId"].Value.ToString();
                txtFullName.Text = dgvDoctors.SelectedRows[0].Cells["FullName"].Value.ToString();
                txtSpecialization.Text = dgvDoctors.SelectedRows[0].Cells["Specialization"].Value.ToString();
            }
        }

        // =========================
        // REQUIRED BY DESIGNER
        // =========================
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void dgvDoctors_CellContentClick_1(object sender, DataGridViewCellEventArgs e) { }

        // =========================
        // CLEAR INPUTS
        // =========================
        private void ClearFields()
        {
            txtId.Clear();
            txtFullName.Clear();
            txtSpecialization.Clear();
        }
    }
}
