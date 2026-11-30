using Medical_Clinic.BLL.DTO;
using Medical_Clinic.BLL.SERVICES;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Medical_Clinic.UI
{
    public partial class LoginForm : Form
    {
        private readonly AuthService authService = new AuthService();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Basic validation
            if (username == "" || password == "")
            {
                lblError.Text = "Please enter username and password.";
                lblError.Visible = true;
                return;
            }

            UserDTO user = authService.Login(username, password);

            if (user == null)
            {
                lblError.Text = "Invalid username or password.";
                lblError.Visible = true;
                return;
            }

            // hide login window
            this.Hide();

            // open main menu with user
            MainMenuForm menu = new MainMenuForm(user);
            menu.Show();
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
