using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace AMS__Airline_Management_System_
{
    public partial class UC_Manager_Manage_Aircraft: UserControl
    {
        string connectionString = @"Data Source=(localdb)\MSSQLLocalDB; Initial Catalog=Airline_MS; Integrated Security=True";
        public UC_Manager_Manage_Aircraft()
        {
            InitializeComponent();
        }
        private void LoadAircraftGrid()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT AircraftName, Model, Capacity, RegistrationNo, Status, LastMaintenance
            FROM Aircraft";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewAircraft.DataSource = dt;

                dataGridViewAircraft.ReadOnly = true;
                dataGridViewAircraft.AllowUserToAddRows = false;
                dataGridViewAircraft.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }
        private void LoadRegistrationNumbers()
        {
            cbRegistration.Items.Clear();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT RegistrationNo FROM Aircraft";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    cbRegistration.Items.Add(dr["RegistrationNo"].ToString());
                }
            }
        }
        private void LoadStatusOptions()
        {
            cbStatus.Items.Clear();
            cbStatus.Items.Add("Active");
            cbStatus.Items.Add("Inactive");
            cbStatus.Items.Add("Maintenance");
        }

        private void UC_Manager_Manage_Aircraft_Load(object sender, EventArgs e)
        {
            LoadRegistrationNumbers();
            LoadStatusOptions();
            LoadAircraftGrid();

            lblAircraftName.Text = "—";
            lblModel.Text = "—";
        }

        private void cbRegistration_SelectedIndexChanged(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT AircraftName, Model, Status
            FROM Aircraft
            WHERE RegistrationNo = @reg";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@reg", cbRegistration.Text);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    lblAircraftName.Text = dr["AircraftName"].ToString();
                    lblModel.Text = dr["Model"].ToString();
                    cbStatus.Text = dr["Status"].ToString();
                }
            }
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (cbRegistration.SelectedIndex == -1 || cbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please select aircraft and status.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Confirm status update?",
                "Update Aircraft Status",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
            UPDATE Aircraft
            SET Status = @status
            WHERE RegistrationNo = @reg";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@status", cbStatus.Text);
                cmd.Parameters.AddWithValue("@reg", cbRegistration.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Aircraft status updated successfully.");
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadRegistrationNumbers();
            cbRegistration.SelectedIndex = -1;
            cbStatus.SelectedIndex = -1;

            lblAircraftName.Text = "—";
            lblModel.Text = "—";

            LoadAircraftGrid();
        }

        private void dataGridViewAircraft_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewAircraft.Rows[e.RowIndex];
                string regNo = row.Cells["RegistrationNo"].Value.ToString();

                cbRegistration.SelectedItem = regNo;
                lblAircraftName.Text = row.Cells["AircraftName"].Value.ToString();
                lblModel.Text = row.Cells["Model"].Value.ToString();
                cbStatus.Text = row.Cells["Status"].Value.ToString();
            }
        }
    }
}
