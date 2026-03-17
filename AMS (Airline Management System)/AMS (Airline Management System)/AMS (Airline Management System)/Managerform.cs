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
    public partial class Managerform: Form
    {
        private Button currentButton = null; // stores the active button

        public Managerform()
        {
            InitializeComponent();
        }
        private void LoadUserControl(UserControl uc)
        {
            panelManager.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelManager.Controls.Add(uc);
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

        private void button1_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Manager_Schedule_Flight());
            ActivateButton(button1);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Manager_Manage_Aircraft());
            ActivateButton(button2);
        }

        private void Managerform_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Manager_Manage_Staff());
            ActivateButton(button3);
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
