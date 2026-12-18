namespace BarbershopManagementSystem
{
    partial class FrmAppointments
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlAppointmentDetails = new System.Windows.Forms.Panel();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.lblBarber = new System.Windows.Forms.Label();
            this.lblService = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.cmbBarber = new System.Windows.Forms.ComboBox();
            this.cmbService = new System.Windows.Forms.ComboBox();
            this.dtpAppointmentDate = new System.Windows.Forms.DateTimePicker();
            this.dtpAppointmentTime = new System.Windows.Forms.DateTimePicker();
            this.cmbAppointmentStatus = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.pnlAppointmentDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(30, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(205, 16);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "\tAPPOINTMENT MANAGEMENT";
            // 
            // pnlAppointmentDetails
            // 
            this.pnlAppointmentDetails.BackColor = System.Drawing.Color.White;
            this.pnlAppointmentDetails.Controls.Add(this.btnUpdate);
            this.pnlAppointmentDetails.Controls.Add(this.btnDelete);
            this.pnlAppointmentDetails.Controls.Add(this.btnClear);
            this.pnlAppointmentDetails.Controls.Add(this.btnAdd);
            this.pnlAppointmentDetails.Controls.Add(this.cmbAppointmentStatus);
            this.pnlAppointmentDetails.Controls.Add(this.dtpAppointmentTime);
            this.pnlAppointmentDetails.Controls.Add(this.dtpAppointmentDate);
            this.pnlAppointmentDetails.Controls.Add(this.cmbService);
            this.pnlAppointmentDetails.Controls.Add(this.cmbBarber);
            this.pnlAppointmentDetails.Controls.Add(this.cmbCustomer);
            this.pnlAppointmentDetails.Controls.Add(this.lblStatus);
            this.pnlAppointmentDetails.Controls.Add(this.lblTime);
            this.pnlAppointmentDetails.Controls.Add(this.lblDate);
            this.pnlAppointmentDetails.Controls.Add(this.lblService);
            this.pnlAppointmentDetails.Controls.Add(this.lblBarber);
            this.pnlAppointmentDetails.Controls.Add(this.lblCustomer);
            this.pnlAppointmentDetails.Location = new System.Drawing.Point(30, 90);
            this.pnlAppointmentDetails.Name = "pnlAppointmentDetails";
            this.pnlAppointmentDetails.Size = new System.Drawing.Size(1020, 300);
            this.pnlAppointmentDetails.TabIndex = 1;
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Location = new System.Drawing.Point(20, 20);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(64, 16);
            this.lblCustomer.TabIndex = 0;
            this.lblCustomer.Text = "Customer";
            // 
            // lblBarber
            // 
            this.lblBarber.AutoSize = true;
            this.lblBarber.Location = new System.Drawing.Point(350, 20);
            this.lblBarber.Name = "lblBarber";
            this.lblBarber.Size = new System.Drawing.Size(48, 16);
            this.lblBarber.TabIndex = 1;
            this.lblBarber.Text = "\tBarber";
            this.lblBarber.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblService
            // 
            this.lblService.AutoSize = true;
            this.lblService.Location = new System.Drawing.Point(680, 20);
            this.lblService.Name = "lblService";
            this.lblService.Size = new System.Drawing.Size(53, 16);
            this.lblService.TabIndex = 2;
            this.lblService.Text = "\tService";
            this.lblService.Click += new System.EventHandler(this.label3_Click);
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(20, 100);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(114, 16);
            this.lblDate.TabIndex = 3;
            this.lblDate.Text = "Appointment Date";
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Location = new System.Drawing.Point(350, 100);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(116, 16);
            this.lblTime.TabIndex = 4;
            this.lblTime.Text = "Appointment Time";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(680, 100);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(122, 16);
            this.lblStatus.TabIndex = 5;
            this.lblStatus.Text = "Appointment Status";
            // 
            // cmbCustomer
            // 
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomer.FormattingEnabled = true;
            this.cmbCustomer.Location = new System.Drawing.Point(20, 50);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(300, 24);
            this.cmbCustomer.TabIndex = 6;
            // 
            // cmbBarber
            // 
            this.cmbBarber.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBarber.FormattingEnabled = true;
            this.cmbBarber.Location = new System.Drawing.Point(350, 50);
            this.cmbBarber.Name = "cmbBarber";
            this.cmbBarber.Size = new System.Drawing.Size(300, 24);
            this.cmbBarber.TabIndex = 7;
            // 
            // cmbService
            // 
            this.cmbService.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbService.FormattingEnabled = true;
            this.cmbService.Location = new System.Drawing.Point(680, 50);
            this.cmbService.Name = "cmbService";
            this.cmbService.Size = new System.Drawing.Size(300, 24);
            this.cmbService.TabIndex = 8;
            // 
            // dtpAppointmentDate
            // 
            this.dtpAppointmentDate.Location = new System.Drawing.Point(20, 125);
            this.dtpAppointmentDate.Name = "dtpAppointmentDate";
            this.dtpAppointmentDate.Size = new System.Drawing.Size(300, 22);
            this.dtpAppointmentDate.TabIndex = 9;
            this.dtpAppointmentDate.TabStop = false;
            // 
            // dtpAppointmentTime
            // 
            this.dtpAppointmentTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpAppointmentTime.Location = new System.Drawing.Point(350, 125);
            this.dtpAppointmentTime.Name = "dtpAppointmentTime";
            this.dtpAppointmentTime.ShowUpDown = true;
            this.dtpAppointmentTime.Size = new System.Drawing.Size(300, 22);
            this.dtpAppointmentTime.TabIndex = 10;
            // 
            // cmbAppointmentStatus
            // 
            this.cmbAppointmentStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAppointmentStatus.FormattingEnabled = true;
            this.cmbAppointmentStatus.Location = new System.Drawing.Point(680, 125);
            this.cmbAppointmentStatus.Name = "cmbAppointmentStatus";
            this.cmbAppointmentStatus.Size = new System.Drawing.Size(300, 24);
            this.cmbAppointmentStatus.TabIndex = 11;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(20, 210);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(170, 40);
            this.btnAdd.TabIndex = 12;
            this.btnAdd.Text = "\tAdd Appointment";
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(590, 210);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(170, 40);
            this.btnClear.TabIndex = 13;
            this.btnClear.Text = "\tClear Fields";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(400, 210);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(170, 40);
            this.btnDelete.TabIndex = 14;
            this.btnDelete.Text = "Delete Appointment";
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(210, 210);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(170, 40);
            this.btnUpdate.TabIndex = 15;
            this.btnUpdate.Text = "\tUpdate Appointment";
            this.btnUpdate.UseVisualStyleBackColor = true;
            // 
            // dgvAppointments
            // 
            this.dgvAppointments.AllowUserToAddRows = false;
            this.dgvAppointments.AllowUserToDeleteRows = false;
            this.dgvAppointments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAppointments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAppointments.Location = new System.Drawing.Point(30, 420);
            this.dgvAppointments.MultiSelect = false;
            this.dgvAppointments.Name = "dgvAppointments";
            this.dgvAppointments.ReadOnly = true;
            this.dgvAppointments.RowHeadersWidth = 51;
            this.dgvAppointments.RowTemplate.Height = 24;
            this.dgvAppointments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAppointments.Size = new System.Drawing.Size(1020, 220);
            this.dgvAppointments.TabIndex = 2;
            // 
            // FrmAppointments
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(1082, 653);
            this.Controls.Add(this.dgvAppointments);
            this.Controls.Add(this.pnlAppointmentDetails);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmAppointments";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Appointment Management";
            this.pnlAppointmentDetails.ResumeLayout(false);
            this.pnlAppointmentDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlAppointmentDetails;
        private System.Windows.Forms.ComboBox cmbCustomer;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblService;
        private System.Windows.Forms.Label lblBarber;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox cmbBarber;
        private System.Windows.Forms.ComboBox cmbService;
        private System.Windows.Forms.DateTimePicker dtpAppointmentTime;
        private System.Windows.Forms.DateTimePicker dtpAppointmentDate;
        private System.Windows.Forms.ComboBox cmbAppointmentStatus;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DataGridView dgvAppointments;
    }
}