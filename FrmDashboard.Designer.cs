namespace BarbershopManagementSystem
{
    partial class FrmDashboard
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
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.btnBarbers = new System.Windows.Forms.Button();
            this.btnServices = new System.Windows.Forms.Button();
            this.btnAppointments = new System.Windows.Forms.Button();
            this.btnQueue = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.pnlCustomers = new System.Windows.Forms.Panel();
            this.pnlBarbers = new System.Windows.Forms.Panel();
            this.pnlAppointments = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTotalCustomersTitle = new System.Windows.Forms.Label();
            this.lblTotalCustomers = new System.Windows.Forms.Label();
            this.lblTotalBarbersTitle = new System.Windows.Forms.Label();
            this.lblTotalBarbers = new System.Windows.Forms.Label();
            this.lblTodayAppointmentsTitle = new System.Windows.Forms.Label();
            this.lblTodayAppointments = new System.Windows.Forms.Label();
            this.lblWaitingQueueTitle = new System.Windows.Forms.Label();
            this.lblWaitingQueue = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlCustomers.SuspendLayout();
            this.pnlBarbers.SuspendLayout();
            this.pnlAppointments.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnReports);
            this.pnlSidebar.Controls.Add(this.btnQueue);
            this.pnlSidebar.Controls.Add(this.btnAppointments);
            this.pnlSidebar.Controls.Add(this.btnServices);
            this.pnlSidebar.Controls.Add(this.btnBarbers);
            this.pnlSidebar.Controls.Add(this.btnCustomers);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(230, 700);
            this.pnlSidebar.TabIndex = 0;
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.Location = new System.Drawing.Point(15, 30);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(106, 16);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "BARBER\'S CUT";
            // 
            // btnDashboard
            // 
            this.btnDashboard.Location = new System.Drawing.Point(15, 120);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(200, 45);
            this.btnDashboard.TabIndex = 1;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = true;
            // 
            // btnCustomers
            // 
            this.btnCustomers.Location = new System.Drawing.Point(15, 175);
            this.btnCustomers.Name = "btnCustomers";
            this.btnCustomers.Size = new System.Drawing.Size(200, 45);
            this.btnCustomers.TabIndex = 2;
            this.btnCustomers.Text = "Customers";
            this.btnCustomers.UseVisualStyleBackColor = true;
            // 
            // btnBarbers
            // 
            this.btnBarbers.Location = new System.Drawing.Point(15, 230);
            this.btnBarbers.Name = "btnBarbers";
            this.btnBarbers.Size = new System.Drawing.Size(200, 45);
            this.btnBarbers.TabIndex = 3;
            this.btnBarbers.Text = "Barbers";
            this.btnBarbers.UseVisualStyleBackColor = true;
            // 
            // btnServices
            // 
            this.btnServices.Location = new System.Drawing.Point(15, 290);
            this.btnServices.Name = "btnServices";
            this.btnServices.Size = new System.Drawing.Size(200, 45);
            this.btnServices.TabIndex = 4;
            this.btnServices.Text = "Services";
            this.btnServices.UseVisualStyleBackColor = true;
            // 
            // btnAppointments
            // 
            this.btnAppointments.Location = new System.Drawing.Point(15, 340);
            this.btnAppointments.Name = "btnAppointments";
            this.btnAppointments.Size = new System.Drawing.Size(200, 45);
            this.btnAppointments.TabIndex = 5;
            this.btnAppointments.Text = "Appointments";
            this.btnAppointments.UseVisualStyleBackColor = true;
            // 
            // btnQueue
            // 
            this.btnQueue.Location = new System.Drawing.Point(15, 395);
            this.btnQueue.Name = "btnQueue";
            this.btnQueue.Size = new System.Drawing.Size(200, 45);
            this.btnQueue.TabIndex = 6;
            this.btnQueue.Text = "Queue Management";
            this.btnQueue.UseVisualStyleBackColor = true;
            // 
            // btnReports
            // 
            this.btnReports.Location = new System.Drawing.Point(15, 450);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(200, 45);
            this.btnReports.TabIndex = 7;
            this.btnReports.Text = "Reports";
            this.btnReports.UseVisualStyleBackColor = true;
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(15, 590);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(200, 45);
            this.btnLogout.TabIndex = 8;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.panel1);
            this.pnlMain.Controls.Add(this.pnlAppointments);
            this.pnlMain.Controls.Add(this.pnlBarbers);
            this.pnlMain.Controls.Add(this.pnlCustomers);
            this.pnlMain.Controls.Add(this.lblDate);
            this.pnlMain.Controls.Add(this.lblWelcome);
            this.pnlMain.Location = new System.Drawing.Point(230, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(870, 700);
            this.pnlMain.TabIndex = 1;
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Location = new System.Drawing.Point(30, 30);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(150, 16);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "\tWelcome to Dashboard";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(30, 80);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(44, 16);
            this.lblDate.TabIndex = 1;
            this.lblDate.Text = "label1";
            // 
            // pnlCustomers
            // 
            this.pnlCustomers.BackColor = System.Drawing.Color.White;
            this.pnlCustomers.Controls.Add(this.lblTotalCustomers);
            this.pnlCustomers.Controls.Add(this.lblTotalCustomersTitle);
            this.pnlCustomers.Location = new System.Drawing.Point(30, 150);
            this.pnlCustomers.Name = "pnlCustomers";
            this.pnlCustomers.Size = new System.Drawing.Size(400, 130);
            this.pnlCustomers.TabIndex = 2;
            // 
            // pnlBarbers
            // 
            this.pnlBarbers.BackColor = System.Drawing.Color.White;
            this.pnlBarbers.Controls.Add(this.lblTotalBarbers);
            this.pnlBarbers.Controls.Add(this.lblTotalBarbersTitle);
            this.pnlBarbers.Location = new System.Drawing.Point(440, 150);
            this.pnlBarbers.Name = "pnlBarbers";
            this.pnlBarbers.Size = new System.Drawing.Size(400, 130);
            this.pnlBarbers.TabIndex = 3;
            // 
            // pnlAppointments
            // 
            this.pnlAppointments.BackColor = System.Drawing.Color.White;
            this.pnlAppointments.Controls.Add(this.lblTodayAppointments);
            this.pnlAppointments.Controls.Add(this.lblTodayAppointmentsTitle);
            this.pnlAppointments.Location = new System.Drawing.Point(30, 310);
            this.pnlAppointments.Name = "pnlAppointments";
            this.pnlAppointments.Size = new System.Drawing.Size(400, 130);
            this.pnlAppointments.TabIndex = 3;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.lblWaitingQueue);
            this.panel1.Controls.Add(this.lblWaitingQueueTitle);
            this.panel1.Location = new System.Drawing.Point(440, 310);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(400, 130);
            this.panel1.TabIndex = 4;
            // 
            // lblTotalCustomersTitle
            // 
            this.lblTotalCustomersTitle.AutoSize = true;
            this.lblTotalCustomersTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTotalCustomersTitle.Name = "lblTotalCustomersTitle";
            this.lblTotalCustomersTitle.Size = new System.Drawing.Size(140, 16);
            this.lblTotalCustomersTitle.TabIndex = 0;
            this.lblTotalCustomersTitle.Text = "TOTAL CUSTOMERS";
            // 
            // lblTotalCustomers
            // 
            this.lblTotalCustomers.AutoSize = true;
            this.lblTotalCustomers.Location = new System.Drawing.Point(20, 55);
            this.lblTotalCustomers.Name = "lblTotalCustomers";
            this.lblTotalCustomers.Size = new System.Drawing.Size(14, 16);
            this.lblTotalCustomers.TabIndex = 1;
            this.lblTotalCustomers.Text = "0";
            // 
            // lblTotalBarbersTitle
            // 
            this.lblTotalBarbersTitle.AutoSize = true;
            this.lblTotalBarbersTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTotalBarbersTitle.Name = "lblTotalBarbersTitle";
            this.lblTotalBarbersTitle.Size = new System.Drawing.Size(119, 16);
            this.lblTotalBarbersTitle.TabIndex = 2;
            this.lblTotalBarbersTitle.Text = "TOTAL BARBERS";
            // 
            // lblTotalBarbers
            // 
            this.lblTotalBarbers.AutoSize = true;
            this.lblTotalBarbers.Location = new System.Drawing.Point(20, 55);
            this.lblTotalBarbers.Name = "lblTotalBarbers";
            this.lblTotalBarbers.Size = new System.Drawing.Size(14, 16);
            this.lblTotalBarbers.TabIndex = 3;
            this.lblTotalBarbers.Text = "0";
            // 
            // lblTodayAppointmentsTitle
            // 
            this.lblTodayAppointmentsTitle.AutoSize = true;
            this.lblTodayAppointmentsTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTodayAppointmentsTitle.Name = "lblTodayAppointmentsTitle";
            this.lblTodayAppointmentsTitle.Size = new System.Drawing.Size(176, 16);
            this.lblTodayAppointmentsTitle.TabIndex = 2;
            this.lblTodayAppointmentsTitle.Text = "TODAY\'S APPOINTMENTS";
            // 
            // lblTodayAppointments
            // 
            this.lblTodayAppointments.AutoSize = true;
            this.lblTodayAppointments.Location = new System.Drawing.Point(20, 55);
            this.lblTodayAppointments.Name = "lblTodayAppointments";
            this.lblTodayAppointments.Size = new System.Drawing.Size(14, 16);
            this.lblTodayAppointments.TabIndex = 2;
            this.lblTodayAppointments.Text = "0";
            // 
            // lblWaitingQueueTitle
            // 
            this.lblWaitingQueueTitle.AutoSize = true;
            this.lblWaitingQueueTitle.Location = new System.Drawing.Point(20, 20);
            this.lblWaitingQueueTitle.Name = "lblWaitingQueueTitle";
            this.lblWaitingQueueTitle.Size = new System.Drawing.Size(153, 16);
            this.lblWaitingQueueTitle.TabIndex = 3;
            this.lblWaitingQueueTitle.Text = "WAITING CUSTOMERS";
            // 
            // lblWaitingQueue
            // 
            this.lblWaitingQueue.AutoSize = true;
            this.lblWaitingQueue.Location = new System.Drawing.Point(30, 55);
            this.lblWaitingQueue.Name = "lblWaitingQueue";
            this.lblWaitingQueue.Size = new System.Drawing.Size(14, 16);
            this.lblWaitingQueue.TabIndex = 3;
            this.lblWaitingQueue.Text = "0";
            // 
            // FrmDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(1082, 653);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MinimizeBox = false;
            this.Name = "FrmDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "\tBarbershop Management Dashboard";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlCustomers.ResumeLayout(false);
            this.pnlCustomers.PerformLayout();
            this.pnlBarbers.ResumeLayout(false);
            this.pnlBarbers.PerformLayout();
            this.pnlAppointments.ResumeLayout(false);
            this.pnlAppointments.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnServices;
        private System.Windows.Forms.Button btnBarbers;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnQueue;
        private System.Windows.Forms.Button btnAppointments;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Panel pnlBarbers;
        private System.Windows.Forms.Panel pnlCustomers;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnlAppointments;
        private System.Windows.Forms.Label lblTodayAppointmentsTitle;
        private System.Windows.Forms.Label lblTotalBarbers;
        private System.Windows.Forms.Label lblTotalBarbersTitle;
        private System.Windows.Forms.Label lblTotalCustomers;
        private System.Windows.Forms.Label lblTotalCustomersTitle;
        private System.Windows.Forms.Label lblWaitingQueue;
        private System.Windows.Forms.Label lblWaitingQueueTitle;
        private System.Windows.Forms.Label lblTodayAppointments;
    }
}