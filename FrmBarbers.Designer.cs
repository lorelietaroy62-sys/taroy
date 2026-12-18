namespace BarbershopManagementSystem
{
    partial class FrmBarbers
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
            this.pnlBarberDetails = new System.Windows.Forms.Panel();
            this.lblBarberName = new System.Windows.Forms.Label();
            this.txtBarberName = new System.Windows.Forms.TextBox();
            this.lblBarberPhone = new System.Windows.Forms.Label();
            this.txtBarberPhone = new System.Windows.Forms.TextBox();
            this.lblBarberStatus = new System.Windows.Forms.Label();
            this.cmbBarberStatus = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dgvBarbers = new System.Windows.Forms.DataGridView();
            this.pnlBarberDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBarbers)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(30, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(163, 16);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "\tBARBER MANAGEMENT";
            // 
            // pnlBarberDetails
            // 
            this.pnlBarberDetails.BackColor = System.Drawing.Color.White;
            this.pnlBarberDetails.Controls.Add(this.btnClear);
            this.pnlBarberDetails.Controls.Add(this.btnDelete);
            this.pnlBarberDetails.Controls.Add(this.btnUpdate);
            this.pnlBarberDetails.Controls.Add(this.btnAdd);
            this.pnlBarberDetails.Controls.Add(this.cmbBarberStatus);
            this.pnlBarberDetails.Controls.Add(this.lblBarberStatus);
            this.pnlBarberDetails.Controls.Add(this.txtBarberPhone);
            this.pnlBarberDetails.Controls.Add(this.lblBarberPhone);
            this.pnlBarberDetails.Controls.Add(this.txtBarberName);
            this.pnlBarberDetails.Controls.Add(this.lblBarberName);
            this.pnlBarberDetails.Location = new System.Drawing.Point(30, 90);
            this.pnlBarberDetails.Name = "pnlBarberDetails";
            this.pnlBarberDetails.Size = new System.Drawing.Size(1020, 210);
            this.pnlBarberDetails.TabIndex = 1;
            // 
            // lblBarberName
            // 
            this.lblBarberName.AutoSize = true;
            this.lblBarberName.Location = new System.Drawing.Point(20, 20);
            this.lblBarberName.Name = "lblBarberName";
            this.lblBarberName.Size = new System.Drawing.Size(68, 16);
            this.lblBarberName.TabIndex = 0;
            this.lblBarberName.Text = "Full Name";
            // 
            // txtBarberName
            // 
            this.txtBarberName.Location = new System.Drawing.Point(20, 50);
            this.txtBarberName.Name = "txtBarberName";
            this.txtBarberName.Size = new System.Drawing.Size(300, 22);
            this.txtBarberName.TabIndex = 1;
            // 
            // lblBarberPhone
            // 
            this.lblBarberPhone.AutoSize = true;
            this.lblBarberPhone.Location = new System.Drawing.Point(350, 20);
            this.lblBarberPhone.Name = "lblBarberPhone";
            this.lblBarberPhone.Size = new System.Drawing.Size(97, 16);
            this.lblBarberPhone.TabIndex = 2;
            this.lblBarberPhone.Text = "Phone Number";
            // 
            // txtBarberPhone
            // 
            this.txtBarberPhone.Location = new System.Drawing.Point(350, 50);
            this.txtBarberPhone.Name = "txtBarberPhone";
            this.txtBarberPhone.Size = new System.Drawing.Size(250, 22);
            this.txtBarberPhone.TabIndex = 3;
            // 
            // lblBarberStatus
            // 
            this.lblBarberStatus.AutoSize = true;
            this.lblBarberStatus.Location = new System.Drawing.Point(650, 20);
            this.lblBarberStatus.Name = "lblBarberStatus";
            this.lblBarberStatus.Size = new System.Drawing.Size(44, 16);
            this.lblBarberStatus.TabIndex = 4;
            this.lblBarberStatus.Text = "\tStatus";
            // 
            // cmbBarberStatus
            // 
            this.cmbBarberStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBarberStatus.FormattingEnabled = true;
            this.cmbBarberStatus.Location = new System.Drawing.Point(650, 50);
            this.cmbBarberStatus.Name = "cmbBarberStatus";
            this.cmbBarberStatus.Size = new System.Drawing.Size(250, 24);
            this.cmbBarberStatus.TabIndex = 5;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(20, 115);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(150, 40);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "Add Barber";
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(190, 115);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(150, 40);
            this.btnUpdate.TabIndex = 7;
            this.btnUpdate.Text = "Update Barber";
            this.btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(360, 115);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(150, 40);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.Text = "\tDelete Barber";
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(530, 115);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(150, 40);
            this.btnClear.TabIndex = 9;
            this.btnClear.Text = "\tClear Fields";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // dgvBarbers
            // 
            this.dgvBarbers.AllowUserToAddRows = false;
            this.dgvBarbers.AllowUserToDeleteRows = false;
            this.dgvBarbers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBarbers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBarbers.Location = new System.Drawing.Point(30, 330);
            this.dgvBarbers.MultiSelect = false;
            this.dgvBarbers.Name = "dgvBarbers";
            this.dgvBarbers.ReadOnly = true;
            this.dgvBarbers.RowHeadersWidth = 51;
            this.dgvBarbers.RowTemplate.Height = 24;
            this.dgvBarbers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBarbers.Size = new System.Drawing.Size(1020, 300);
            this.dgvBarbers.TabIndex = 2;
            // 
            // FrmBarbers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(1082, 653);
            this.Controls.Add(this.dgvBarbers);
            this.Controls.Add(this.pnlBarberDetails);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmBarbers";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "\tBarber Management";
            this.pnlBarberDetails.ResumeLayout(false);
            this.pnlBarberDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBarbers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlBarberDetails;
        private System.Windows.Forms.Label lblBarberName;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.ComboBox cmbBarberStatus;
        private System.Windows.Forms.Label lblBarberStatus;
        private System.Windows.Forms.TextBox txtBarberPhone;
        private System.Windows.Forms.Label lblBarberPhone;
        private System.Windows.Forms.TextBox txtBarberName;
        private System.Windows.Forms.DataGridView dgvBarbers;
    }
}