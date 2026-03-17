namespace AMS__Airline_Management_System_
{
    partial class UC_Manager_Manage_Aircraft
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
            this.dataGridViewAircraft = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.btnUpdateStatus = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lbAircraftName = new System.Windows.Forms.Label();
            this.lbAircraftModel = new System.Windows.Forms.Label();
            this.lbRegistrationNumber = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.cbRegistration = new System.Windows.Forms.ComboBox();
            this.lblAircraftName = new System.Windows.Forms.Label();
            this.lblModel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAircraft)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewAircraft
            // 
            this.dataGridViewAircraft.BackgroundColor = System.Drawing.Color.DeepSkyBlue;
            this.dataGridViewAircraft.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewAircraft.Location = new System.Drawing.Point(0, 228);
            this.dataGridViewAircraft.Name = "dataGridViewAircraft";
            this.dataGridViewAircraft.RowHeadersWidth = 51;
            this.dataGridViewAircraft.RowTemplate.Height = 24;
            this.dataGridViewAircraft.Size = new System.Drawing.Size(623, 331);
            this.dataGridViewAircraft.TabIndex = 1;
            this.dataGridViewAircraft.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewAircraft_CellClick);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Palatino Linotype", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(16, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(259, 31);
            this.label3.TabIndex = 9;
            this.label3.Text = "Manage Aircraft Status";
            // 
            // btnUpdateStatus
            // 
            this.btnUpdateStatus.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateStatus.Location = new System.Drawing.Point(191, 181);
            this.btnUpdateStatus.Name = "btnUpdateStatus";
            this.btnUpdateStatus.Size = new System.Drawing.Size(109, 41);
            this.btnUpdateStatus.TabIndex = 10;
            this.btnUpdateStatus.Text = "Update";
            this.btnUpdateStatus.UseVisualStyleBackColor = true;
            this.btnUpdateStatus.Click += new System.EventHandler(this.btnUpdateStatus_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Location = new System.Drawing.Point(306, 181);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(109, 41);
            this.btnRefresh.TabIndex = 11;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lbAircraftName
            // 
            this.lbAircraftName.AutoSize = true;
            this.lbAircraftName.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAircraftName.Location = new System.Drawing.Point(43, 140);
            this.lbAircraftName.Name = "lbAircraftName";
            this.lbAircraftName.Size = new System.Drawing.Size(125, 23);
            this.lbAircraftName.TabIndex = 16;
            this.lbAircraftName.Text = "Aircraft Name:";
            // 
            // lbAircraftModel
            // 
            this.lbAircraftModel.AutoSize = true;
            this.lbAircraftModel.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAircraftModel.Location = new System.Drawing.Point(317, 140);
            this.lbAircraftModel.Name = "lbAircraftModel";
            this.lbAircraftModel.Size = new System.Drawing.Size(126, 23);
            this.lbAircraftModel.TabIndex = 17;
            this.lbAircraftModel.Text = "Aircraft Model:";
            // 
            // lbRegistrationNumber
            // 
            this.lbRegistrationNumber.AutoSize = true;
            this.lbRegistrationNumber.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRegistrationNumber.Location = new System.Drawing.Point(112, 72);
            this.lbRegistrationNumber.Name = "lbRegistrationNumber";
            this.lbRegistrationNumber.Size = new System.Drawing.Size(134, 23);
            this.lbRegistrationNumber.TabIndex = 20;
            this.lbRegistrationNumber.Text = "Registration No:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(334, 72);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(176, 23);
            this.label5.TabIndex = 22;
            this.label5.Text = "Select Aircraft Status:";
            // 
            // cbStatus
            // 
            this.cbStatus.FormattingEnabled = true;
            this.cbStatus.Location = new System.Drawing.Point(338, 98);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(172, 24);
            this.cbStatus.TabIndex = 23;
            // 
            // cbRegistration
            // 
            this.cbRegistration.FormattingEnabled = true;
            this.cbRegistration.Location = new System.Drawing.Point(116, 98);
            this.cbRegistration.Name = "cbRegistration";
            this.cbRegistration.Size = new System.Drawing.Size(130, 24);
            this.cbRegistration.TabIndex = 24;
            this.cbRegistration.SelectedIndexChanged += new System.EventHandler(this.cbRegistration_SelectedIndexChanged);
            // 
            // lblAircraftName
            // 
            this.lblAircraftName.AutoSize = true;
            this.lblAircraftName.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAircraftName.Location = new System.Drawing.Point(174, 140);
            this.lblAircraftName.Name = "lblAircraftName";
            this.lblAircraftName.Size = new System.Drawing.Size(114, 25);
            this.lblAircraftName.TabIndex = 25;
            this.lblAircraftName.Text = "Select Aircraft";
            // 
            // lblModel
            // 
            this.lblModel.AutoSize = true;
            this.lblModel.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModel.Location = new System.Drawing.Point(449, 140);
            this.lblModel.Name = "lblModel";
            this.lblModel.Size = new System.Drawing.Size(114, 25);
            this.lblModel.TabIndex = 26;
            this.lblModel.Text = "Select Aircraft";
            // 
            // UC_Manager_Manage_Aircraft
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.CornflowerBlue;
            this.Controls.Add(this.lblModel);
            this.Controls.Add(this.lblAircraftName);
            this.Controls.Add(this.cbRegistration);
            this.Controls.Add(this.cbStatus);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lbRegistrationNumber);
            this.Controls.Add(this.lbAircraftModel);
            this.Controls.Add(this.lbAircraftName);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnUpdateStatus);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dataGridViewAircraft);
            this.Name = "UC_Manager_Manage_Aircraft";
            this.Size = new System.Drawing.Size(623, 559);
            this.Load += new System.EventHandler(this.UC_Manager_Manage_Aircraft_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAircraft)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewAircraft;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnUpdateStatus;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lbAircraftName;
        private System.Windows.Forms.Label lbAircraftModel;
        private System.Windows.Forms.Label lbRegistrationNumber;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.ComboBox cbRegistration;
        private System.Windows.Forms.Label lblAircraftName;
        private System.Windows.Forms.Label lblModel;
    }
}
