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
    public partial class UC_Manager_Schedule_Flight: UserControl
    {
        int selectedAircraftCapacity = 0;
        string connectionString = @"Data Source=(localdb)\MSSQLLocalDB; Initial Catalog=Airline_MS; Integrated Security=True";
        public UC_Manager_Schedule_Flight()
        {
            InitializeComponent();
        }
        private void LoadAircrafts()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT AircraftID, RegistrationNo 
                    FROM Aircraft
                    WHERE Status = 'Active'";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbAircraft.DisplayMember = "RegistrationNo";
                cmbAircraft.ValueMember = "AircraftID";
                cmbAircraft.DataSource = dt;
            }
        }
        private void LoadAirports()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT AirportID, Name FROM Airport";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbDepartureAirport.DisplayMember = "Name";
                cmbDepartureAirport.ValueMember = "AirportID";
                cmbDepartureAirport.DataSource = dt.Copy();

                cmbArrivalAirport.DisplayMember = "Name";
                cmbArrivalAirport.ValueMember = "AirportID";
                cmbArrivalAirport.DataSource = dt;
            }
        }
        private void LoadFlights()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                    F.FlightCode,
                    DA.Name AS DepartureAirport,
                    AA.Name AS ArrivalAirport,
                    F.Duration,
                    F.Status
                    FROM Flights F
                    INNER JOIN Airport DA ON F.DepartureAirportID = DA.AirportID
                    INNER JOIN Airport AA ON F.ArrivalAirportID = AA.AirportID";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }
        private void UC_Manager_Schedule_Flight_Load(object sender, EventArgs e)
        {
            LoadAircrafts();
            LoadAirports();
            LoadFlights();
        }

        private void cmbAircraft_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAircraft.SelectedValue == null || cmbAircraft.SelectedValue is DataRowView)
                return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT AircraftName, Model, Capacity 
                    FROM Aircraft 
                    WHERE AircraftID = @ID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ID", cmbAircraft.SelectedValue);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    lblAircraftName.Text = dr["AircraftName"].ToString();
                    lblAircraftModel.Text = dr["Model"].ToString();
                    lblAircraftCapacity.Text = dr["Capacity"].ToString();
                    selectedAircraftCapacity = Convert.ToInt32(dr["Capacity"]);
                }
            }
        }
        private void CalculateDuration()
        {
            if (dtpArrival.Value > dtpDeparture.Value)
            {
                TimeSpan duration = dtpArrival.Value - dtpDeparture.Value;
                txtDuration.Text = duration.ToString(@"hh\:mm");
            }
            else
            {
                txtDuration.Clear();
            }
        }
        private void dtpArrival_ValueChanged(object sender, EventArgs e)
        {
            CalculateDuration();
        }

        private void dtpDeparture_ValueChanged(object sender, EventArgs e)
        {
            CalculateDuration();
        }

        private void btnSchedule_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFlightCode.Text) ||
    string.IsNullOrWhiteSpace(txtGateNo.Text) ||
    string.IsNullOrWhiteSpace(txtPassengers.Text) ||
    string.IsNullOrWhiteSpace(txtTicketPrice.Text) ||
    string.IsNullOrWhiteSpace(txtDuration.Text))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            if (cmbDepartureAirport.SelectedValue.Equals(cmbArrivalAirport.SelectedValue))
            {
                MessageBox.Show("Departure and Arrival airports cannot be same.");
                return;
            }

            if (dtpArrival.Value <= dtpDeparture.Value)
            {
                MessageBox.Show("Arrival time must be greater than Departure time.");
                return;
            }

            int passengers = Convert.ToInt32(txtPassengers.Text);
            if (passengers > selectedAircraftCapacity)
            {
                MessageBox.Show("Passenger count exceeds aircraft capacity.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO Flights
                    (FlightCode, AircraftID, DepartureAirportID, ArrivalAirportID,
                     DepartureTime, ArrivalTime, Duration, GateNo,
                     PassengersCount, TicketPrice, Status)
                    VALUES
                    (@Code, @Aircraft, @Dep, @Arr,
                     @DepTime, @ArrTime, @Duration, @Gate,
                     @Passengers, @Price, 'Scheduled')";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Code", txtFlightCode.Text);
                cmd.Parameters.AddWithValue("@Aircraft", cmbAircraft.SelectedValue);
                cmd.Parameters.AddWithValue("@Dep", cmbDepartureAirport.SelectedValue);
                cmd.Parameters.AddWithValue("@Arr", cmbArrivalAirport.SelectedValue);
                cmd.Parameters.AddWithValue("@DepTime", dtpDeparture.Value);
                cmd.Parameters.AddWithValue("@ArrTime", dtpArrival.Value);
                cmd.Parameters.AddWithValue("@Duration", txtDuration.Text);
                cmd.Parameters.AddWithValue("@Gate", txtGateNo.Text);
                cmd.Parameters.AddWithValue("@Passengers", passengers);
                cmd.Parameters.AddWithValue("@Price", Convert.ToInt32(txtTicketPrice.Text));

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Flight Scheduled Successfully!");
            LoadFlights();
            ClearFields();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ClearFields();
            LoadFlights();
        }
        private void ClearFields()
        {
            txtFlightCode.Clear();
            txtGateNo.Clear();
            txtPassengers.Clear();
            txtTicketPrice.Clear();
            txtDuration.Clear();
            lblAircraftName.Text = "-";
            lblAircraftModel.Text = "-";
            lblAircraftCapacity.Text = "-";
        }
    }
}
