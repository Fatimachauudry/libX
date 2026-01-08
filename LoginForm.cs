using Library_Management;
using LibraryManagement.BLL; // Connects to your logic layer
using System;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class LoginForm : Form
    {
        // Calling your AuthManager class from the BLL folder
        private readonly AuthManager _auth = new AuthManager();

        public LoginForm()
        {
            InitializeComponent();
        }


        private void btnSignIn_Click(object sender, EventArgs e)
        {
            // Validate credentials using your BLL logic
            if (_auth.Login(txtUser.Text, txtPass.Text))
            {

                MessageBox.Show("Login Successful!");
                MessageBox.Show("Welcome to Library Management system!", "Login Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 1. Hide the Login Form
                this.Hide();

                // 2. Open the Dashboard
                MainDashboard dash = new MainDashboard();

                // 3. Ensure the app closes fully when the dashboard is closed
                dash.FormClosed += (s, args) => Application.Exit();

                dash.Show();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
     
      
    }
}