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
    public partial class UC_Ceo_Generate_Report: UserControl
    {
        //Connection string with the database
        string connectionString = @"Data Source=(localdb)\MSSQLLocalDB; Initial Catalog=Airline_MS; Integrated Security=True";
        public UC_Ceo_Generate_Report()
        {
            InitializeComponent();
        }
        private void LoadData(string query)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewReport.DataSource = dt;
            }
        }
        private void UC_Ceo_Generate_Report_Load(object sender, EventArgs e)
        {
            dataGridViewReport.ReadOnly = true;
            dataGridViewReport.AllowUserToAddRows = false;
            dataGridViewReport.AllowUserToDeleteRows = false;
            dataGridViewReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnFlights_Click(object sender, EventArgs e)
        {
            string query = @"
        SELECT 
            FlightCode,
            DepartureTime,
            ArrivalTime,
            Status,
            PassengersCount,
            TicketPrice
        FROM Flights";

            LoadData(query);
        }

        private void btnFinance_Click(object sender, EventArgs e)
        {
            string query = @"
        SELECT 
            F.FlightCode,
            FC.FuelExpense,
            FC.SalariesCost,
            FC.TicketsRevenue,
            FC.ProfitOrLoss
        FROM Fuel_Cost FC
        INNER JOIN Flights F ON FC.FlightID = F.FlightID";

            LoadData(query);
        }

        private void btnAircraft_Click(object sender, EventArgs e)
        {
            string query = @"
        SELECT 
            AircraftID,
            AircraftName,
            Model,
            Capacity,
            RegistrationNo,
            Status,
            LastMaintenance
        FROM Aircraft";

            LoadData(query);
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            string query = @"
        SELECT 
            FullName,
            Role,
            ExperienceLevel,
            PhoneNo,
            Email,
            Status
        FROM Crew";

            LoadData(query);
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            string query = @"
        SELECT 
            U.Username,
            U.Email,
            R.RoleName,
            U.LastLogin
        FROM Users U
        INNER JOIN Roles R ON U.RoleID = R.RoleID
        WHERE R.RoleName <> 'CEO'";

            LoadData(query);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dataGridViewReport.DataSource = null;
        }
    }
}
