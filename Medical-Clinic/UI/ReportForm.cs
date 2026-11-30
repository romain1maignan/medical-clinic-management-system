using System;
using System.Linq;
using System.Windows.Forms;
using Medical_Clinic.DAL;

namespace Medical_Clinic
{
    public partial class ReportForm : Form
    {
        private HealthCareClinicDB_group3Entities db;

        public ReportForm()
        {
            InitializeComponent();
            db = new HealthCareClinicDB_group3Entities();
        }

        // =========================
        // FORM LOAD
        // =========================
        private void ReportForm_Load(object sender, EventArgs e)
        {
            cmbReportType.Items.AddRange(new string[]
            {
                "Rooms Report",
                "Doctors Report",
                "Patients Report"
            });

            cmbReportType.SelectedIndex = 0;
        }

        // =========================
        // LOAD REPORT
        // =========================
        private void btnLoadReport_Click(object sender, EventArgs e)
        {
            try
            {
                db.Dispose();
                db = new HealthCareClinicDB_group3Entities();

                dgvReport.DataSource = null;
                dgvReport.AutoGenerateColumns = true;

                if (cmbReportType.Text == "Rooms Report")
                {
                    dgvReport.DataSource = db.Rooms.ToList();
                }
                else if (cmbReportType.Text == "Doctors Report")
                {
                    dgvReport.DataSource = db.Doctors
                        .Select(d => new
                        {
                            d.DoctorId,
                            DoctorName = d.User.FirstName + " " + d.User.LastName,
                            d.Specialization,
                            d.IsAvailable
                        }).ToList();
                }
                else if (cmbReportType.Text == "Patients Report")
                {
                    dgvReport.DataSource = db.Patients.ToList();
                }

                dgvReport.ClearSelection();
                MessageBox.Show("✅ Report loaded successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ REPORT ERROR:\n" + ex.Message);
            }
        }

        // =========================
        // CLOSE
        // =========================
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
