namespace AMS__Airline_Management_System_
{
    partial class UC_Manager_Schedule_Flight
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbAircraft = new System.Windows.Forms.ComboBox();
            this.cmbDepartureAirport = new System.Windows.Forms.ComboBox();
            this.cmbArrivalAirport = new System.Windows.Forms.ComboBox();
            this.dtpDeparture = new System.Windows.Forms.DateTimePicker();
            this.dtpArrival = new System.Windows.Forms.DateTimePicker();
            this.txtFlightCode = new System.Windows.Forms.TextBox();
            this.txtGateNo = new System.Windows.Forms.TextBox();
            this.txtPassengers = new System.Windows.Forms.TextBox();
            this.txtTicketPrice = new System.Windows.Forms.TextBox();
            this.lblAircraftName = new System.Windows.Forms.Label();
            this.lblAircraftModel = new System.Windows.Forms.Label();
            this.lblAircraftCapacity = new System.Windows.Forms.Label();
            this.btnSchedule = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.txtDuration = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.DeepSkyBlue;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(0, 300);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(623, 259);
            this.dataGridView1.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Palatino Linotype", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(16, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(189, 31);
            this.label3.TabIndex = 9;
            this.label3.Text = "Schedule Flights";
            // 
            // cmbAircraft
            // 
            this.cmbAircraft.FormattingEnabled = true;
            this.cmbAircraft.Location = new System.Drawing.Point(153, 66);
            this.cmbAircraft.Name = "cmbAircraft";
            this.cmbAircraft.Size = new System.Drawing.Size(134, 24);
            this.cmbAircraft.TabIndex = 10;
            this.cmbAircraft.SelectedIndexChanged += new System.EventHandler(this.cmbAircraft_SelectedIndexChanged);
            // 
            // cmbDepartureAirport
            // 
            this.cmbDepartureAirport.FormattingEnabled = true;
            this.cmbDepartureAirport.Location = new System.Drawing.Point(153, 96);
            this.cmbDepartureAirport.Name = "cmbDepartureAirport";
            this.cmbDepartureAirport.Size = new System.Drawing.Size(134, 24);
            this.cmbDepartureAirport.TabIndex = 11;
            // 
            // cmbArrivalAirport
            // 
            this.cmbArrivalAirport.FormattingEnabled = true;
            this.cmbArrivalAirport.Location = new System.Drawing.Point(153, 153);
            this.cmbArrivalAirport.Name = "cmbArrivalAirport";
            this.cmbArrivalAirport.Size = new System.Drawing.Size(134, 24);
            this.cmbArrivalAirport.TabIndex = 12;
            // 
            // dtpDeparture
            // 
            this.dtpDeparture.CustomFormat = "dd MMM yyyy  hh:mm tt";
            this.dtpDeparture.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDeparture.Location = new System.Drawing.Point(59, 126);
            this.dtpDeparture.Name = "dtpDeparture";
            this.dtpDeparture.ShowUpDown = true;
            this.dtpDeparture.Size = new System.Drawing.Size(228, 22);
            this.dtpDeparture.TabIndex = 13;
            this.dtpDeparture.ValueChanged += new System.EventHandler(this.dtpDeparture_ValueChanged);
            // 
            // dtpArrival
            // 
            this.dtpArrival.CustomFormat = "dd MMM yyyy  hh:mm tt";
            this.dtpArrival.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpArrival.Location = new System.Drawing.Point(59, 183);
            this.dtpArrival.Name = "dtpArrival";
            this.dtpArrival.ShowUpDown = true;
            this.dtpArrival.Size = new System.Drawing.Size(228, 22);
            this.dtpArrival.TabIndex = 14;
            this.dtpArrival.ValueChanged += new System.EventHandler(this.dtpArrival_ValueChanged);
            // 
            // txtFlightCode
            // 
            this.txtFlightCode.Location = new System.Drawing.Point(430, 66);
            this.txtFlightCode.Name = "txtFlightCode";
            this.txtFlightCode.Size = new System.Drawing.Size(145, 22);
            this.txtFlightCode.TabIndex = 15;
            // 
            // txtGateNo
            // 
            this.txtGateNo.Location = new System.Drawing.Point(430, 94);
            this.txtGateNo.Name = "txtGateNo";
            this.txtGateNo.Size = new System.Drawing.Size(145, 22);
            this.txtGateNo.TabIndex = 16;
            // 
            // txtPassengers
            // 
            this.txtPassengers.Location = new System.Drawing.Point(430, 122);
            this.txtPassengers.Name = "txtPassengers";
            this.txtPassengers.Size = new System.Drawing.Size(145, 22);
            this.txtPassengers.TabIndex = 18;
            // 
            // txtTicketPrice
            // 
            this.txtTicketPrice.Location = new System.Drawing.Point(430, 150);
            this.txtTicketPrice.Name = "txtTicketPrice";
            this.txtTicketPrice.Size = new System.Drawing.Size(145, 22);
            this.txtTicketPrice.TabIndex = 19;
            // 
            // lblAircraftName
            // 
            this.lblAircraftName.AutoSize = true;
            this.lblAircraftName.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAircraftName.Location = new System.Drawing.Point(457, 174);
            this.lblAircraftName.Name = "lblAircraftName";
            this.lblAircraftName.Size = new System.Drawing.Size(56, 23);
            this.lblAircraftName.TabIndex = 21;
            this.lblAircraftName.Text = "Name";
            // 
            // lblAircraftModel
            // 
            this.lblAircraftModel.AutoSize = true;
            this.lblAircraftModel.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAircraftModel.Location = new System.Drawing.Point(457, 199);
            this.lblAircraftModel.Name = "lblAircraftModel";
            this.lblAircraftModel.Size = new System.Drawing.Size(57, 23);
            this.lblAircraftModel.TabIndex = 22;
            this.lblAircraftModel.Text = "Model";
            // 
            // lblAircraftCapacity
            // 
            this.lblAircraftCapacity.AutoSize = true;
            this.lblAircraftCapacity.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAircraftCapacity.Location = new System.Drawing.Point(457, 222);
            this.lblAircraftCapacity.Name = "lblAircraftCapacity";
            this.lblAircraftCapacity.Size = new System.Drawing.Size(78, 23);
            this.lblAircraftCapacity.TabIndex = 23;
            this.lblAircraftCapacity.Text = "Capacity";
            // 
            // btnSchedule
            // 
            this.btnSchedule.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSchedule.Location = new System.Drawing.Point(198, 253);
            this.btnSchedule.Name = "btnSchedule";
            this.btnSchedule.Size = new System.Drawing.Size(109, 41);
            this.btnSchedule.TabIndex = 24;
            this.btnSchedule.Text = "Schedule";
            this.btnSchedule.UseVisualStyleBackColor = true;
            this.btnSchedule.Click += new System.EventHandler(this.btnSchedule_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Location = new System.Drawing.Point(313, 253);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(109, 41);
            this.btnRefresh.TabIndex = 25;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(50, 64);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 23);
            this.label1.TabIndex = 27;
            this.label1.Text = "Aircraft ID:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(55, 97);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 23);
            this.label2.TabIndex = 28;
            this.label2.Text = "Departure:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(78, 151);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(69, 23);
            this.label4.TabIndex = 29;
            this.label4.Text = "Arrival:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(50, 211);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(83, 23);
            this.label5.TabIndex = 30;
            this.label5.Text = "Duration:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(309, 64);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(101, 23);
            this.label6.TabIndex = 31;
            this.label6.Text = "Flight Code:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(309, 92);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(77, 23);
            this.label7.TabIndex = 32;
            this.label7.Text = "Gate No:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(309, 120);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(98, 23);
            this.label8.TabIndex = 33;
            this.label8.Text = "Passengers:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(309, 148);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(103, 23);
            this.label9.TabIndex = 34;
            this.label9.Text = "Ticket Price:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(307, 174);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(125, 23);
            this.label10.TabIndex = 35;
            this.label10.Text = "Aircraft Name:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(307, 199);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(126, 23);
            this.label11.TabIndex = 36;
            this.label11.Text = "Aircraft Model:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(304, 222);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(147, 23);
            this.label12.TabIndex = 37;
            this.label12.Text = "Aircraft Capacity:";
            // 
            // txtDuration
            // 
            this.txtDuration.Location = new System.Drawing.Point(139, 211);
            this.txtDuration.Name = "txtDuration";
            this.txtDuration.Size = new System.Drawing.Size(148, 22);
            this.txtDuration.TabIndex = 38;
            // 
            // UC_Manager_Schedule_Flight
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.CornflowerBlue;
            this.Controls.Add(this.txtDuration);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnSchedule);
            this.Controls.Add(this.lblAircraftCapacity);
            this.Controls.Add(this.lblAircraftModel);
            this.Controls.Add(this.lblAircraftName);
            this.Controls.Add(this.txtTicketPrice);
            this.Controls.Add(this.txtPassengers);
            this.Controls.Add(this.txtGateNo);
            this.Controls.Add(this.txtFlightCode);
            this.Controls.Add(this.dtpArrival);
            this.Controls.Add(this.dtpDeparture);
            this.Controls.Add(this.cmbArrivalAirport);
            this.Controls.Add(this.cmbDepartureAirport);
            this.Controls.Add(this.cmbAircraft);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dataGridView1);
            this.Name = "UC_Manager_Schedule_Flight";
            this.Size = new System.Drawing.Size(623, 559);
            this.Load += new System.EventHandler(this.UC_Manager_Schedule_Flight_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbAircraft;
        private System.Windows.Forms.ComboBox cmbDepartureAirport;
        private System.Windows.Forms.ComboBox cmbArrivalAirport;
        private System.Windows.Forms.DateTimePicker dtpDeparture;
        private System.Windows.Forms.DateTimePicker dtpArrival;
        private System.Windows.Forms.TextBox txtFlightCode;
        private System.Windows.Forms.TextBox txtGateNo;
        private System.Windows.Forms.TextBox txtPassengers;
        private System.Windows.Forms.TextBox txtTicketPrice;
        private System.Windows.Forms.Label lblAircraftName;
        private System.Windows.Forms.Label lblAircraftModel;
        private System.Windows.Forms.Label lblAircraftCapacity;
        private System.Windows.Forms.Button btnSchedule;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtDuration;
    }
}
