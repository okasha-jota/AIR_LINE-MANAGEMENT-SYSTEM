namespace AMS__Airline_Management_System_
{
    partial class CEOform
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.panelCEO = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.GenerateReport = new System.Windows.Forms.Button();
            this.manageAdmin = new System.Windows.Forms.Button();
            this.panelCEO1 = new System.Windows.Forms.Panel();
            this.btnExit = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackgroundImage = global::AMS__Airline_Management_System_.Properties.Resources.WhatsApp_Image_2025_12_25_at_2_48_42_PM;
            this.groupBox1.Controls.Add(this.btnExit);
            this.groupBox1.Controls.Add(this.panelCEO);
            this.groupBox1.Controls.Add(this.btnLogout);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.GenerateReport);
            this.groupBox1.Controls.Add(this.manageAdmin);
            this.groupBox1.Location = new System.Drawing.Point(-5, -35);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(290, 606);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // panelCEO
            // 
            this.panelCEO.Location = new System.Drawing.Point(287, 32);
            this.panelCEO.Name = "panelCEO";
            this.panelCEO.Size = new System.Drawing.Size(623, 559);
            this.panelCEO.TabIndex = 1;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.Red;
            this.btnLogout.Font = new System.Drawing.Font("Palatino Linotype", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnLogout.Location = new System.Drawing.Point(17, 541);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(79, 41);
            this.btnLogout.TabIndex = 5;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(226, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 27);
            this.label1.TabIndex = 2;
            this.label1.Text = "CEO";
            // 
            // GenerateReport
            // 
            this.GenerateReport.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GenerateReport.Location = new System.Drawing.Point(72, 322);
            this.GenerateReport.Name = "GenerateReport";
            this.GenerateReport.Size = new System.Drawing.Size(152, 70);
            this.GenerateReport.TabIndex = 1;
            this.GenerateReport.Text = "Generate Report";
            this.GenerateReport.UseVisualStyleBackColor = true;
            this.GenerateReport.Click += new System.EventHandler(this.GenerateReport_Click);
            // 
            // manageAdmin
            // 
            this.manageAdmin.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.manageAdmin.Location = new System.Drawing.Point(72, 237);
            this.manageAdmin.Name = "manageAdmin";
            this.manageAdmin.Size = new System.Drawing.Size(152, 70);
            this.manageAdmin.TabIndex = 0;
            this.manageAdmin.Text = "Manage Admins";
            this.manageAdmin.UseVisualStyleBackColor = true;
            this.manageAdmin.Click += new System.EventHandler(this.manageAdmin_Click);
            // 
            // panelCEO1
            // 
            this.panelCEO1.Location = new System.Drawing.Point(282, 0);
            this.panelCEO1.Name = "panelCEO1";
            this.panelCEO1.Size = new System.Drawing.Size(623, 565);
            this.panelCEO1.TabIndex = 1;
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.Red;
            this.btnExit.Location = new System.Drawing.Point(17, 47);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(50, 23);
            this.btnExit.TabIndex = 10;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // CEOform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(905, 559);
            this.Controls.Add(this.panelCEO1);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CEOform";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CEOform";
            this.Load += new System.EventHandler(this.CEOform_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button GenerateReport;
        private System.Windows.Forms.Button manageAdmin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelCEO;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel panelCEO1;
        private System.Windows.Forms.Button btnExit;
    }
}