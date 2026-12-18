namespace BarbershopManagementSystem
{
    partial class FrmQueue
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
            this.pnlQueueDetails = new System.Windows.Forms.Panel();
            this.lblAppointment = new System.Windows.Forms.Label();
            this.cmbAppointment = new System.Windows.Forms.ComboBox();
            this.lblQueueNumber = new System.Windows.Forms.Label();
            this.txtQueueNumber = new System.Windows.Forms.TextBox();
            this.lblQueueStatus = new System.Windows.Forms.Label();
            this.cmbQueueStatus = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblQueueDate = new System.Windows.Forms.Label();
            this.dtpQueueDate = new System.Windows.Forms.DateTimePicker();
            this.mySqlDataAdapter1 = new MySql.Data.MySqlClient.MySqlDataAdapter();
            this.dgvQueue = new System.Windows.Forms.DataGridView();
            this.pnlQueueDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQueue)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(30, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(155, 16);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "\tQUEUE MANAGEMENT";
            // 
            // pnlQueueDetails
            // 
            this.pnlQueueDetails.BackColor = System.Drawing.Color.White;
            this.pnlQueueDetails.Controls.Add(this.dtpQueueDate);
            this.pnlQueueDetails.Controls.Add(this.lblQueueDate);
            this.pnlQueueDetails.Controls.Add(this.btnClear);
            this.pnlQueueDetails.Controls.Add(this.btnDelete);
            this.pnlQueueDetails.Controls.Add(this.btnAdd);
            this.pnlQueueDetails.Controls.Add(this.cmbQueueStatus);
            this.pnlQueueDetails.Controls.Add(this.btnUpdate);
            this.pnlQueueDetails.Controls.Add(this.txtQueueNumber);
            this.pnlQueueDetails.Controls.Add(this.lblQueueNumber);
            this.pnlQueueDetails.Controls.Add(this.lblQueueStatus);
            this.pnlQueueDetails.Controls.Add(this.cmbAppointment);
            this.pnlQueueDetails.Controls.Add(this.lblAppointment);
            this.pnlQueueDetails.Location = new System.Drawing.Point(30, 90);
            this.pnlQueueDetails.Name = "pnlQueueDetails";
            this.pnlQueueDetails.Size = new System.Drawing.Size(1020, 250);
            this.pnlQueueDetails.TabIndex = 1;
            // 
            // lblAppointment
            // 
            this.lblAppointment.AutoSize = true;
            this.lblAppointment.Location = new System.Drawing.Point(20, 20);
            this.lblAppointment.Name = "lblAppointment";
            this.lblAppointment.Size = new System.Drawing.Size(82, 16);
            this.lblAppointment.TabIndex = 0;
            this.lblAppointment.Text = "\tAppointment";
            // 
            // cmbAppointment
            // 
            this.cmbAppointment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAppointment.FormattingEnabled = true;
            this.cmbAppointment.Location = new System.Drawing.Point(20, 50);
            this.cmbAppointment.Name = "cmbAppointment";
            this.cmbAppointment.Size = new System.Drawing.Size(300, 24);
            this.cmbAppointment.TabIndex = 1;
            // 
            // lblQueueNumber
            // 
            this.lblQueueNumber.AutoSize = true;
            this.lblQueueNumber.Location = new System.Drawing.Point(350, 20);
            this.lblQueueNumber.Name = "lblQueueNumber";
            this.lblQueueNumber.Size = new System.Drawing.Size(98, 16);
            this.lblQueueNumber.TabIndex = 2;
            this.lblQueueNumber.Text = "\tQueue Number";
            // 
            // txtQueueNumber
            // 
            this.txtQueueNumber.Location = new System.Drawing.Point(350, 50);
            this.txtQueueNumber.Name = "txtQueueNumber";
            this.txtQueueNumber.ReadOnly = true;
            this.txtQueueNumber.Size = new System.Drawing.Size(250, 22);
            this.txtQueueNumber.TabIndex = 3;
            // 
            // lblQueueStatus
            // 
            this.lblQueueStatus.AutoSize = true;
            this.lblQueueStatus.Location = new System.Drawing.Point(20, 100);
            this.lblQueueStatus.Name = "lblQueueStatus";
            this.lblQueueStatus.Size = new System.Drawing.Size(87, 16);
            this.lblQueueStatus.TabIndex = 4;
            this.lblQueueStatus.Text = "Queue Status";
            // 
            // cmbQueueStatus
            // 
            this.cmbQueueStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbQueueStatus.FormattingEnabled = true;
            this.cmbQueueStatus.Location = new System.Drawing.Point(20, 130);
            this.cmbQueueStatus.Name = "cmbQueueStatus";
            this.cmbQueueStatus.Size = new System.Drawing.Size(300, 24);
            this.cmbQueueStatus.TabIndex = 5;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(20, 185);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(150, 40);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "\tAdd to Queue";
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(190, 185);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(150, 40);
            this.btnUpdate.TabIndex = 7;
            this.btnUpdate.Text = "\tUpdate Status";
            this.btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(360, 185);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(150, 40);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.Text = "\tDelete";
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(530, 185);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(150, 40);
            this.btnClear.TabIndex = 9;
            this.btnClear.Text = "\tClear";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // lblQueueDate
            // 
            this.lblQueueDate.AutoSize = true;
            this.lblQueueDate.Location = new System.Drawing.Point(650, 20);
            this.lblQueueDate.Name = "lblQueueDate";
            this.lblQueueDate.Size = new System.Drawing.Size(79, 16);
            this.lblQueueDate.TabIndex = 10;
            this.lblQueueDate.Text = "Queue Date";
            // 
            // dtpQueueDate
            // 
            this.dtpQueueDate.Location = new System.Drawing.Point(650, 50);
            this.dtpQueueDate.Name = "dtpQueueDate";
            this.dtpQueueDate.Size = new System.Drawing.Size(300, 22);
            this.dtpQueueDate.TabIndex = 11;
            // 
            // mySqlDataAdapter1
            // 
            this.mySqlDataAdapter1.DeleteCommand = null;
            this.mySqlDataAdapter1.InsertCommand = null;
            this.mySqlDataAdapter1.SelectCommand = null;
            this.mySqlDataAdapter1.UpdateCommand = null;
            // 
            // dgvQueue
            // 
            this.dgvQueue.AllowUserToAddRows = false;
            this.dgvQueue.AllowUserToDeleteRows = false;
            this.dgvQueue.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvQueue.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvQueue.Location = new System.Drawing.Point(30, 370);
            this.dgvQueue.MultiSelect = false;
            this.dgvQueue.Name = "dgvQueue";
            this.dgvQueue.ReadOnly = true;
            this.dgvQueue.RowHeadersWidth = 51;
            this.dgvQueue.RowTemplate.Height = 24;
            this.dgvQueue.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvQueue.Size = new System.Drawing.Size(1020, 270);
            this.dgvQueue.TabIndex = 2;
            // 
            // FrmQueue
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(1082, 653);
            this.Controls.Add(this.dgvQueue);
            this.Controls.Add(this.pnlQueueDetails);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmQueue";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmQueue\tQueue Management";
            this.pnlQueueDetails.ResumeLayout(false);
            this.pnlQueueDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQueue)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlQueueDetails;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.ComboBox cmbQueueStatus;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.TextBox txtQueueNumber;
        private System.Windows.Forms.Label lblQueueNumber;
        private System.Windows.Forms.Label lblQueueStatus;
        private System.Windows.Forms.ComboBox cmbAppointment;
        private System.Windows.Forms.Label lblAppointment;
        private System.Windows.Forms.DateTimePicker dtpQueueDate;
        private System.Windows.Forms.Label lblQueueDate;
        private MySql.Data.MySqlClient.MySqlDataAdapter mySqlDataAdapter1;
        private System.Windows.Forms.DataGridView dgvQueue;
    }
}