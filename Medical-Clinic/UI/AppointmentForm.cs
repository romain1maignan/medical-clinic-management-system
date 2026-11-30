using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;
using Medical_Clinic.DAL;

namespace Medical_Clinic.UI
{
    public partial class AppointmentForm : Form
    {
        private HealthCareClinicDB_group3Entities dbContext = new HealthCareClinicDB_group3Entities();

        private int currentAppointmentId = 0;
        private bool hasUnsavedChanges = false;

        public AppointmentForm()
        {
            InitializeComponent();
            InitializeCustomComponents();
        }

        // =========================
        // INIT
        // =========================
        private void InitializeCustomComponents()
        {
            textBox6.Text = DateTime.Today.ToString("yyyy-MM-dd");
            textBox10.Text = DateTime.Now.ToString("HH:mm");
            LoadAppointments();
        }

        private void AppointmentForm_Load(object sender, EventArgs e)
        {
            LoadAppointments();
        }

        // =========================
        // ✅ LOAD GRID VIEW
        // =========================
        private void LoadAppointments()
        {
            dgvAppointments.DataSource = dbContext.Appointments
                .Select(a => new
                {
                    a.AppointmentId,
                    a.PatientId,
                    a.DoctorId,
                    a.RoomId,
                    a.AppointmentDate,
                    a.DurationMinutes,
                    a.Reason,
                    a.Status
                })
                .OrderByDescending(a => a.AppointmentDate)
                .ToList();
        }

        // =========================
        // ✅ SAVE APPOINTMENT
        // =========================
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateAppointmentData()) return;

                Appointment appointment;

                if (currentAppointmentId == 0)
                {
                    appointment = new Appointment();
                    dbContext.Appointments.Add(appointment);
                    appointment.CreatedOn = DateTime.Now;
                }
                else
                {
                    appointment = dbContext.Appointments.Find(currentAppointmentId);
                    appointment.ModifiedOn = DateTime.Now;
                }

                SetAppointmentProperties(appointment);

                if (CheckSchedulingConflict(appointment, currentAppointmentId))
                {
                    MessageBox.Show("Doctor already booked at this time.");
                    return;
                }

                dbContext.SaveChanges();
                MessageBox.Show("✅ Appointment saved!");

                LoadAppointments();
                ClearForm();
                hasUnsavedChanges = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // =========================
        // ✅ COMPLETE APPOINTMENT
        // =========================
        private void btnComplete_Click(object sender, EventArgs e)
        {
            if (currentAppointmentId == 0) return;

            var appt = dbContext.Appointments.Find(currentAppointmentId);
            appt.Status = "Completed";
            appt.ModifiedOn = DateTime.Now;

            dbContext.SaveChanges();
            LoadAppointments();
            ClearForm();
        }

        // =========================
        // ✅ VALIDATION
        // =========================
        private bool ValidateAppointmentData()
        {
            if (!int.TryParse(txtId.Text, out int patientId)) return false;
            if (!int.TryParse(textBox1.Text, out int doctorId)) return false;

            if (!dbContext.Patients.Any(p => p.PatientId == patientId)) return false;
            if (!dbContext.Doctors.Any(d => d.DoctorId == doctorId)) return false;

            if (!DateTime.TryParse(textBox6.Text + " " + textBox10.Text, out _)) return false;

            return true;
        }

        // =========================
        // ✅ SET DATA
        // =========================
        private void SetAppointmentProperties(Appointment appointment)
        {
            appointment.PatientId = int.Parse(txtId.Text);
            appointment.DoctorId = int.Parse(textBox1.Text);
            appointment.RoomId = 1;
            appointment.AppointmentDate = DateTime.Parse(textBox6.Text + " " + textBox10.Text);
            appointment.DurationMinutes = 30;
            appointment.Status = "Scheduled";
            appointment.Reason = "Consultation";
            appointment.Notes = $"Patient: {txtFullName.Text} {txtLastName.Text}";
        }

        // =========================
        // ✅ CONFLICT CHECK
        // =========================
        private bool CheckSchedulingConflict(Appointment appointment, int excludeAppointmentId = 0)
        {
            var doctorAppointments = dbContext.Appointments
                .Where(a => a.DoctorId == appointment.DoctorId &&
                            a.Status != "Cancelled" &&
                            a.AppointmentId != excludeAppointmentId)
                .ToList();

            foreach (var a in doctorAppointments)
            {
                DateTime start = a.AppointmentDate;
                DateTime end = start.AddMinutes(a.DurationMinutes);

                if (appointment.AppointmentDate < end &&
                    appointment.AppointmentDate.AddMinutes(appointment.DurationMinutes) > start)
                    return true;
            }
            return false;
        }

        // =========================
        // ✅ AUTO-LOAD PATIENT
        // =========================
        private void txtId_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id)) return;

            var patient = dbContext.Patients.Find(id);
            if (patient == null) return;

            txtFullName.Text = patient.FirstName;
            txtLastName.Text = patient.LastName;
            txtDob.Value = patient.DateOfBirth;
            txtPhone.Text = patient.PhoneNumber;
            txtEmail.Text = patient.Email;
        }

        // =========================
        // ✅ AUTO-LOAD DOCTOR
        // =========================
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int id)) return;

            var doctor = dbContext.Doctors.Include(d => d.User).FirstOrDefault(d => d.DoctorId == id);
            if (doctor == null) return;

            textBox5.Text = doctor.User.FirstName;
            textBox2.Text = doctor.User.LastName;
            textBox3.Text = doctor.User.Phone;
            textBox4.Text = doctor.User.Email;
        }

        // =========================
        // ✅ FORM HELPERS
        // =========================
        private void ClearForm()
        {
            txtId.Clear();
            txtFullName.Clear();
            txtLastName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            currentAppointmentId = 0;
        }

        private void btnCancel_Click(object sender, EventArgs e) => ClearForm();

        private void btnExit_Click(object sender, EventArgs e) => this.Close();
    }
}
