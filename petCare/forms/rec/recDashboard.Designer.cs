namespace petCare.forms.rec
{
    partial class recDashboard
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
            this.label1 = new System.Windows.Forms.Label();
            this.UserName = new System.Windows.Forms.Label();
            this.btnlogout = new System.Windows.Forms.Button();
            this.btnGenerateBills = new System.Windows.Forms.Button();
            this.btnManageAppointment = new System.Windows.Forms.Button();
            this.btnPayment = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(318, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(468, 50);
            this.label1.TabIndex = 0;
            this.label1.Text = "Receptionist Dashboard";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // UserName
            // 
            this.UserName.AutoSize = true;
            this.UserName.Font = new System.Drawing.Font("Microsoft YaHei UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UserName.Location = new System.Drawing.Point(484, 176);
            this.UserName.Name = "UserName";
            this.UserName.Size = new System.Drawing.Size(170, 39);
            this.UserName.TabIndex = 1;
            this.UserName.Text = "UserName";
            // 
            // btnlogout
            // 
            this.btnlogout.BackColor = System.Drawing.Color.Red;
            this.btnlogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlogout.Location = new System.Drawing.Point(887, 41);
            this.btnlogout.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.btnlogout.Name = "btnlogout";
            this.btnlogout.Size = new System.Drawing.Size(130, 50);
            this.btnlogout.TabIndex = 2;
            this.btnlogout.Text = "Logout";
            this.btnlogout.UseVisualStyleBackColor = false;
            this.btnlogout.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnGenerateBills
            // 
            this.btnGenerateBills.Font = new System.Drawing.Font("Microsoft YaHei", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerateBills.Location = new System.Drawing.Point(726, 368);
            this.btnGenerateBills.Name = "btnGenerateBills";
            this.btnGenerateBills.Size = new System.Drawing.Size(232, 67);
            this.btnGenerateBills.TabIndex = 3;
            this.btnGenerateBills.Text = "GenerateBills";
            this.btnGenerateBills.UseVisualStyleBackColor = true;
            // 
            // btnManageAppointment
            // 
            this.btnManageAppointment.Font = new System.Drawing.Font("Microsoft YaHei", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageAppointment.Location = new System.Drawing.Point(391, 368);
            this.btnManageAppointment.Name = "btnManageAppointment";
            this.btnManageAppointment.Size = new System.Drawing.Size(312, 67);
            this.btnManageAppointment.TabIndex = 4;
            this.btnManageAppointment.Text = "ManageAppointment";
            this.btnManageAppointment.UseVisualStyleBackColor = true;
            this.btnManageAppointment.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnPayment
            // 
            this.btnPayment.Font = new System.Drawing.Font("Microsoft YaHei", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPayment.Location = new System.Drawing.Point(130, 368);
            this.btnPayment.Name = "btnPayment";
            this.btnPayment.Size = new System.Drawing.Size(240, 67);
            this.btnPayment.TabIndex = 5;
            this.btnPayment.Text = "ProcessPayment";
            this.btnPayment.UseVisualStyleBackColor = true;
            // 
            // recDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::petCare.Properties.Resources.Media__3_;
            this.ClientSize = new System.Drawing.Size(1049, 656);
            this.Controls.Add(this.btnPayment);
            this.Controls.Add(this.btnManageAppointment);
            this.Controls.Add(this.btnGenerateBills);
            this.Controls.Add(this.btnlogout);
            this.Controls.Add(this.UserName);
            this.Controls.Add(this.label1);
            this.Name = "recDashboard";
            this.Text = "recDashboard";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label UserName;
        private System.Windows.Forms.Button btnlogout;
        private System.Windows.Forms.Button btnGenerateBills;
        private System.Windows.Forms.Button btnManageAppointment;
        private System.Windows.Forms.Button btnPayment;
    }
}