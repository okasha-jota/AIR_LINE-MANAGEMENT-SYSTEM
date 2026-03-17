using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AMS__Airline_Management_System_
{
    public partial class CEOform: Form
    {
        private Button currentButton = null; // stores the active button
        public CEOform()
        {
            InitializeComponent();
        }
        private void LoadUserControl(UserControl uc)
        {
            panelCEO1.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelCEO1.Controls.Add(uc);
            uc.BringToFront();
        }
        private void ActivateButton(Button btn)
        {
            // Reset previous button if there was one
            if (currentButton != null)
            {
                currentButton.BackColor = Color.FromKnownColor(KnownColor.Control); // default button color
                currentButton.ForeColor = Color.Black; // optional: reset text color
            }

            // Set new button as active
            currentButton = btn;
            currentButton.BackColor = Color.LightBlue; // active color
            currentButton.ForeColor = Color.White; // optional: active text color
        }

        private void CEOform_Load(object sender, EventArgs e)
        {

        }

        private void manageAdmin_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Ceo_Manage_Admin());
            ActivateButton(manageAdmin);
        }

        private void GenerateReport_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Ceo_Generate_Report());
            ActivateButton(GenerateReport);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
    "Are you sure you want to logout?",
    "Confirm Logout",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                LoginForm login = new LoginForm();
                login.Show();
                this.Hide();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Are you sure you want to exit the application?",
        "Exit Confirmation",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
