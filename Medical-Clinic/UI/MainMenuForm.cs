using System;
using System.Windows.Forms;
using Medical_Clinic.BLL.DTO;

namespace Medical_Clinic.UI
{
    public partial class MainMenuForm : Form
    {
        private UserDTO loggedUser;

        public MainMenuForm(UserDTO user)
        {
            InitializeComponent();
            loggedUser = user;
        }

        private void MainMenuForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Welcome, {loggedUser.FullName} ({loggedUser.Role})";

            // Role-based visibility
            if (loggedUser.Role == "Doctor")
            {
                btnPatients.Visible = false;
                btnRooms.Visible = false;
                btnReports.Visible = false;
                btnDoctors.Visible = false;   // Doctors cannot manage other doctors
            }

            if (loggedUser.Role == "Receptionist")
            {
                btnReports.Visible = false;
            }
        }

        private void btnDoctors_Click(object sender, EventArgs e)
        {
            DoctorForm df = new DoctorForm(loggedUser);
            df.ShowDialog();
        }

        private void btnPatients_Click(object sender, EventArgs e)
        {
            PatientForm pf = new PatientForm();
            pf.ShowDialog();
        }

        private void btnAppointments_Click(object sender, EventArgs e)
        {
            AppointmentForm af = new AppointmentForm();
            af.ShowDialog();
        }

        private void btnRooms_Click(object sender, EventArgs e)
        {
            RoomForm rf = new RoomForm();
            rf.ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            ReportForm rp = new ReportForm();
            rp.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Application.Exit();    // FULL exit (prevents "file is locked" errors)
        }
    }
}

