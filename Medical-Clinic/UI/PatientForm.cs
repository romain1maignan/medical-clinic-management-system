using Medical_Clinic.BLL.SERVICES;
using Medical_Clinic.DAL;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace Medical_Clinic.UI
{
    public partial class PatientForm : Form
    {
        private HealthCareClinicDB_group3Entities dbContext = new HealthCareClinicDB_group3Entities();
        private PatientService patientService = new PatientService();

        public PatientForm()
        {
            InitializeComponent();
            InitializeGenderComboBox();
        }

        private void PatientForm_Load_1(object sender, EventArgs e)
        {
            LoadAllPatients();
            ClearMessages();
            ClearForm();
        }

        private void InitializeGenderComboBox()
        {
            cmbGender.Items.AddRange(new string[] { "Male", "Female", "Other" });
            cmbGender.SelectedIndex = 0;
        }

        #region Button Click Events

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchPatients();
        }

        private void btnLoadAll_Click(object sender, EventArgs e)
        {
            LoadAllPatients();
            ClearMessages();
            lblInfo.Text = "Loaded all patients.";
            lblInfo.Visible = true;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (!ValidatePatientData())
                return;

            try
            {
                var patient = new Patient
                {
                    FirstName = txtFirstName.Text.Trim(),
                    LastName = txtLastName.Text.Trim(),
                    DateOfBirth = txtDob.Value,
                    Gender = cmbGender.Text,
                    PhoneNumber = txtPhone.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    EmergencyContact = txtEmergencyContact.Text.Trim(),
                    MedicalNotes = txtMedicalNotes.Text.Trim(),
                    CreatedOn = DateTime.Now
                };

                dbContext.Patients.Add(patient);
                dbContext.SaveChanges();

                ClearMessages();
                lblInfo.Text = "Patient inserted successfully!";
                lblInfo.Visible = true;

                LoadAllPatients();
                ClearForm();
            }
            catch (Exception ex)
            {
                ShowError($"Error inserting patient: {ex.Message}");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int patientId) || patientId <= 0)
            {
                ShowError("Please select a patient to update.");
                return;
            }

            if (!ValidatePatientData())
                return;

            try
            {
                var patient = dbContext.Patients.Find(patientId);
                if (patient == null)
                {
                    ShowError("Patient not found!");
                    return;
                }

                patient.FirstName = txtFirstName.Text.Trim();
                patient.LastName = txtLastName.Text.Trim();
                patient.DateOfBirth = txtDob.Value;
                patient.Gender = cmbGender.Text;
                patient.PhoneNumber = txtPhone.Text.Trim();
                patient.Email = txtEmail.Text.Trim();
                patient.Address = txtAddress.Text.Trim();
                patient.EmergencyContact = txtEmergencyContact.Text.Trim();
                patient.MedicalNotes = txtMedicalNotes.Text.Trim();
                patient.ModifiedOn = DateTime.Now;

                dbContext.SaveChanges();

                ClearMessages();
                lblInfo.Text = "Patient updated successfully!";
                lblInfo.Visible = true;

                LoadAllPatients();
            }
            catch (Exception ex)
            {
                ShowError($"Error updating patient: {ex.Message}");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int patientId) || patientId <= 0)
            {
                ShowError("Please select a patient to delete.");
                return;
            }

            var result = MessageBox.Show(
                "Are you sure you want to delete this patient?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                var patient = dbContext.Patients.Find(patientId);
                if (patient == null)
                {
                    ShowError("Patient not found!");
                    return;
                }

                dbContext.Patients.Remove(patient);
                dbContext.SaveChanges();

                ClearMessages();
                lblInfo.Text = "Patient deleted successfully!";
                lblInfo.Visible = true;

                LoadAllPatients();
                ClearForm();
            }
            catch (Exception ex)
            {
                ShowError($"Error deleting patient: {ex.Message}");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            ClearMessages();
            lblInfo.Text = "Form cleared.";
            lblInfo.Visible = true;
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "CSV files (*.csv)|*.csv|Excel files (*.xlsx)|*.xlsx";
                saveFileDialog.Title = "Export Patients";
                saveFileDialog.FileName = $"Patients_{DateTime.Now:yyyyMMdd_HHmmss}";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // Basic export logic - you can enhance this
                    if (dgvPatients.Rows.Count > 0)
                    {
                        // Simple CSV export
                        if (saveFileDialog.FileName.EndsWith(".csv"))
                        {
                            ExportToCSV(saveFileDialog.FileName);
                        }
                        // You could add Excel export here
                    }

                    ClearMessages();
                    lblInfo.Text = $"Patients exported to {saveFileDialog.FileName}";
                    lblInfo.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ShowError($"Error exporting: {ex.Message}");
            }
        }

        #endregion

        #region Search Functionality

        private void SearchPatients()
        {
            try
            {
                string nameSearch = txtSearchName.Text.Trim();
                string phoneSearch = txtSearchPhone.Text.Trim();

                var query = dbContext.Patients.AsQueryable();

                // Search by name (if provided)
                if (!string.IsNullOrWhiteSpace(nameSearch))
                {
                    query = query.Where(p =>
                        p.FirstName.Contains(nameSearch) ||
                        p.LastName.Contains(nameSearch) ||
                        (p.FirstName + " " + p.LastName).Contains(nameSearch));
                }

                // Search by phone (if provided)
                if (!string.IsNullOrWhiteSpace(phoneSearch))
                {
                    query = query.Where(p => p.PhoneNumber.Contains(phoneSearch));
                }

                // Execute query and bind to DataGridView
                var patients = query
                    .Select(p => new
                    {
                        ID = p.PatientId,
                        FirstName = p.FirstName,
                        LastName = p.LastName,
                        DateOfBirth = p.DateOfBirth,
                        Gender = p.Gender,
                        Phone = p.PhoneNumber,
                        Email = p.Email,
                        Address = p.Address,
                        EmergencyContact = p.EmergencyContact
                    })
                    .OrderBy(p => p.LastName)
                    .ThenBy(p => p.FirstName)
                    .ToList();

                dgvPatients.DataSource = patients;

                // Format columns
                if (dgvPatients.Columns.Count > 0)
                {
                    dgvPatients.Columns["ID"].HeaderText = "ID";
                    dgvPatients.Columns["FirstName"].HeaderText = "First Name";
                    dgvPatients.Columns["LastName"].HeaderText = "Last Name";
                    dgvPatients.Columns["DateOfBirth"].HeaderText = "Date of Birth";
                    dgvPatients.Columns["Gender"].HeaderText = "Gender";
                    dgvPatients.Columns["Phone"].HeaderText = "Phone";
                    dgvPatients.Columns["Email"].HeaderText = "Email";
                    dgvPatients.Columns["Address"].HeaderText = "Address";
                    dgvPatients.Columns["EmergencyContact"].HeaderText = "Emergency Contact";

                    // Format date column
                    if (dgvPatients.Columns["DateOfBirth"] != null)
                    {
                        dgvPatients.Columns["DateOfBirth"].DefaultCellStyle.Format = "yyyy-MM-dd";
                    }
                }

                ClearMessages();
                lblInfo.Text = $"Found {patients.Count} patient(s)";
                lblInfo.Visible = true;
            }
            catch (Exception ex)
            {
                ShowError($"Error searching patients: {ex.Message}");
            }
        }

        #endregion

        #region Data Loading

        private void LoadAllPatients()
        {
            try
            {
                var patients = dbContext.Patients
                    .Select(p => new
                    {
                        ID = p.PatientId,
                        FirstName = p.FirstName,
                        LastName = p.LastName,
                        DateOfBirth = p.DateOfBirth,
                        Gender = p.Gender,
                        Phone = p.PhoneNumber,
                        Email = p.Email,
                        Address = p.Address,
                        EmergencyContact = p.EmergencyContact
                    })
                    .OrderBy(p => p.LastName)
                    .ThenBy(p => p.FirstName)
                    .ToList();

                dgvPatients.DataSource = patients;

                // Format columns
                if (dgvPatients.Columns.Count > 0)
                {
                    dgvPatients.Columns["ID"].HeaderText = "ID";
                    dgvPatients.Columns["FirstName"].HeaderText = "First Name";
                    dgvPatients.Columns["LastName"].HeaderText = "Last Name";
                    dgvPatients.Columns["DateOfBirth"].HeaderText = "Date of Birth";
                    dgvPatients.Columns["Gender"].HeaderText = "Gender";
                    dgvPatients.Columns["Phone"].HeaderText = "Phone";
                    dgvPatients.Columns["Email"].HeaderText = "Email";
                    dgvPatients.Columns["Address"].HeaderText = "Address";
                    dgvPatients.Columns["EmergencyContact"].HeaderText = "Emergency Contact";

                    // Format date column
                    if (dgvPatients.Columns["DateOfBirth"] != null)
                    {
                        dgvPatients.Columns["DateOfBirth"].DefaultCellStyle.Format = "yyyy-MM-dd";
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Error loading patients: {ex.Message}");
            }
        }

        private void dgvPatients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvPatients.Rows[e.RowIndex].Cells["ID"].Value != null)
            {
                int patientId = Convert.ToInt32(dgvPatients.Rows[e.RowIndex].Cells["ID"].Value);
                LoadPatientDetails(patientId);
            }
        }

        private void LoadPatientDetails(int patientId)
        {
            try
            {
                var patient = dbContext.Patients.Find(patientId);
                if (patient != null)
                {
                    txtId.Text = patient.PatientId.ToString();
                    txtFirstName.Text = patient.FirstName;
                    txtLastName.Text = patient.LastName;
                    txtDob.Value = patient.DateOfBirth;
                    cmbGender.Text = patient.Gender;
                    txtPhone.Text = patient.PhoneNumber;
                    txtEmail.Text = patient.Email;
                    txtAddress.Text = patient.Address;
                    txtEmergencyContact.Text = patient.EmergencyContact;
                    txtMedicalNotes.Text = patient.MedicalNotes;
                }
            }
            catch (Exception ex)
            {
                ShowError($"Error loading patient details: {ex.Message}");
            }
        }

        #endregion

        #region Helper Methods

        private bool ValidatePatientData()
        {
            // Validate First Name
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                ShowError("Please enter First Name.");
                txtFirstName.Focus();
                return false;
            }

            // Validate Last Name
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                ShowError("Please enter Last Name.");
                txtLastName.Focus();
                return false;
            }

            // Validate Date of Birth (not in future)
            if (txtDob.Value > DateTime.Now)
            {
                ShowError("Date of Birth cannot be in the future.");
                txtDob.Focus();
                return false;
            }

            // Validate Phone Number
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                ShowError("Please enter Phone Number.");
                txtPhone.Focus();
                return false;
            }

            // Validate Email format (optional, but check if provided)
            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                try
                {
                    var addr = new System.Net.Mail.MailAddress(txtEmail.Text);
                    if (addr.Address != txtEmail.Text)
                    {
                        ShowError("Please enter a valid email address.");
                        txtEmail.Focus();
                        return false;
                    }
                }
                catch
                {
                    ShowError("Please enter a valid email address.");
                    txtEmail.Focus();
                    return false;
                }
            }

            return true;
        }

        private void ClearForm()
        {
            txtId.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtDob.Value = DateTime.Now.AddYears(-30); // Default to 30 years ago
            cmbGender.SelectedIndex = 0;
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            txtEmergencyContact.Clear();
            txtMedicalNotes.Clear();

            // Clear search boxes
            txtSearchName.Clear();
            txtSearchPhone.Clear();
        }

        private void ClearMessages()
        {
            lblError.Visible = false;
            lblInfo.Visible = false;
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
            lblInfo.Visible = false;
        }

        private void ExportToCSV(string filePath)
        {
            using (System.IO.StreamWriter writer = new System.IO.StreamWriter(filePath))
            {
                // Write header
                writer.WriteLine("ID,First Name,Last Name,Date of Birth,Gender,Phone,Email,Address,Emergency Contact");

                // Write data
                foreach (DataGridViewRow row in dgvPatients.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        writer.WriteLine($"\"{row.Cells["ID"].Value}\"," +
                                         $"\"{row.Cells["FirstName"].Value}\"," +
                                         $"\"{row.Cells["LastName"].Value}\"," +
                                         $"\"{row.Cells["DateOfBirth"].Value}\"," +
                                         $"\"{row.Cells["Gender"].Value}\"," +
                                         $"\"{row.Cells["Phone"].Value}\"," +
                                         $"\"{row.Cells["Email"].Value}\"," +
                                         $"\"{row.Cells["Address"].Value}\"," +
                                         $"\"{row.Cells["EmergencyContact"].Value}\"");
                    }
                }
            }
        }

        #endregion

        #region TextBox Events

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow only digits, backspace, and dash
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }

        // Optional: Add Enter key support for search
        private void txtSearchName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                SearchPatients();
                e.Handled = true;
            }
        }

        private void txtSearchPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                SearchPatients();
                e.Handled = true;
            }
        }

        #endregion
    }
}