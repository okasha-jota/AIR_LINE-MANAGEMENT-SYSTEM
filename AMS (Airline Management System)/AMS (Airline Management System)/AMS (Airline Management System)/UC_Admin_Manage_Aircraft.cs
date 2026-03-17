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
    public partial class UC_Admin_Manage_Aircraft: UserControl
    {
        int selectedAircraftID = 0;
        string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;
              Initial Catalog=Airline_MS;
              Integrated Security=True";
        public UC_Admin_Manage_Aircraft()
        {
            InitializeComponent();
        }
        private void LoadAircraft()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT AircraftID,
                                        Model,
                                        Capacity,
                                        RegistrationNo,
                                        AircraftName,
                                        Status,
                                        LastMaintenance
                                 FROM Aircraft";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridViewAircraft.DataSource = dt;
                dataGridViewAircraft.Columns["AircraftID"].Visible = false;
            }
        }
        private void ClearFields()
        {
            tbModel.Clear();
            tbCapacity.Clear();
            tbRegistrationNo.Clear();
            tbAircraftName.Clear();
            selectedAircraftID = 0;
        }
        private void UC_Admin_Manage_Aircraft_Load(object sender, EventArgs e)
        {
            LoadAircraft();

            // Admin can ONLY view these
            //cbStatus.Enabled = false;
            //dtLastMaintenance.Enabled = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (tbModel.Text == "" ||
                tbCapacity.Text == "" ||
                tbRegistrationNo.Text == "" ||
                tbAircraftName.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            if (!int.TryParse(tbCapacity.Text, out _))
            {
                MessageBox.Show("Capacity must be numeric");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Aircraft
                    (Model, Capacity, RegistrationNo, AircraftName)
                    VALUES
                    (@Model, @Capacity, @RegNo, @AircraftName)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Model", tbModel.Text);
                cmd.Parameters.AddWithValue("@Capacity", tbCapacity.Text);
                cmd.Parameters.AddWithValue("@RegNo", tbRegistrationNo.Text);
                cmd.Parameters.AddWithValue("@AircraftName", tbAircraftName.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            LoadAircraft();
            ClearFields();
            MessageBox.Show("Aircraft added successfully");
        }

        private void dataGridViewAircraft_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dataGridViewAircraft.Rows[e.RowIndex];

                selectedAircraftID =
                    Convert.ToInt32(row.Cells["AircraftID"].Value);

                tbModel.Text = row.Cells["Model"].Value.ToString();
                tbCapacity.Text = row.Cells["Capacity"].Value.ToString();
                tbRegistrationNo.Text = row.Cells["RegistrationNo"].Value.ToString();
                tbAircraftName.Text = row.Cells["AircraftName"].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedAircraftID == 0)
            {
                MessageBox.Show("Select an aircraft first");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Aircraft
                    SET Model=@Model,
                        Capacity=@Capacity,
                        RegistrationNo=@RegNo,
                        AircraftName=@AircraftName
                    WHERE AircraftID=@ID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Model", tbModel.Text);
                cmd.Parameters.AddWithValue("@Capacity", tbCapacity.Text);
                cmd.Parameters.AddWithValue("@RegNo", tbRegistrationNo.Text);
                cmd.Parameters.AddWithValue("@AircraftName", tbAircraftName.Text);
                cmd.Parameters.AddWithValue("@ID", selectedAircraftID);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            LoadAircraft();
            ClearFields();
            MessageBox.Show("Aircraft updated successfully");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedAircraftID == 0)
            {
                MessageBox.Show("Select an aircraft first");
                return;
            }

            DialogResult dr = MessageBox.Show(
                "Are you sure you want to delete this aircraft?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (dr == DialogResult.No) return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd =
                    new SqlCommand("DELETE FROM Aircraft WHERE AircraftID=@ID", con);

                cmd.Parameters.AddWithValue("@ID", selectedAircraftID);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            LoadAircraft();
            ClearFields();
            MessageBox.Show("Aircraft deleted successfully");
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAircraft();
            ClearFields();
        }
    }
}
