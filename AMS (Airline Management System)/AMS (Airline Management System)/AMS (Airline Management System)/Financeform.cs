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
    public partial class Financeform: Form
    {
        private Button currentButton = null; // stores the active button
        public Financeform()
        {
            InitializeComponent();
        }
        private void LoadUserControl(UserControl uc)
        {
            panelFinance.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelFinance.Controls.Add(uc);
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

        private void Financeform_Load(object sender, EventArgs e)
        {

        }

        private void btnCost_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Finance_Enter_Cost());
            ActivateButton(btnCost);
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Finance_View_Revenue());
            ActivateButton(btnReport);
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
