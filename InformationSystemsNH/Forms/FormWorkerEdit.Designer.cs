using System.Windows.Forms;

namespace InformationSystemsNH.Forms
{
    partial class FormWorkerEdit
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtWorkerName;
        private System.Windows.Forms.TextBox txtWorkerEmail;
        private System.Windows.Forms.TextBox txtWorkerPhone;
        private System.Windows.Forms.DateTimePicker dtpRegistration;
        private System.Windows.Forms.TextBox txtWorkerPosition;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblWorkerName;
        private System.Windows.Forms.Label lblWorkerEmail;
        private System.Windows.Forms.Label lblWorkerPhone;
        private System.Windows.Forms.Label lblRegistration;
        private System.Windows.Forms.Label lblWorkerPosition;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblWorkerName = new System.Windows.Forms.Label();
            this.txtWorkerName = new System.Windows.Forms.TextBox();
            this.lblWorkerEmail = new System.Windows.Forms.Label();
            this.txtWorkerEmail = new System.Windows.Forms.TextBox();
            this.lblWorkerPhone = new System.Windows.Forms.Label();
            this.txtWorkerPhone = new System.Windows.Forms.TextBox();
            this.lblRegistration = new System.Windows.Forms.Label();
            this.dtpRegistration = new System.Windows.Forms.DateTimePicker();
            this.lblWorkerPosition = new System.Windows.Forms.Label();
            this.txtWorkerPosition = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblWorkerName
            // 
            this.lblWorkerName.Location = new System.Drawing.Point(10, 19);
            this.lblWorkerName.Name = "lblWorkerName";
            this.lblWorkerName.Size = new System.Drawing.Size(69, 20);
            this.lblWorkerName.TabIndex = 0;
            this.lblWorkerName.Text = "ФИО:";
            // 
            // txtWorkerName
            // 
            this.txtWorkerName.Location = new System.Drawing.Point(86, 16);
            this.txtWorkerName.Name = "txtWorkerName";
            this.txtWorkerName.Size = new System.Drawing.Size(215, 20);
            this.txtWorkerName.TabIndex = 1;
            // 
            // lblWorkerEmail
            // 
            this.lblWorkerEmail.Location = new System.Drawing.Point(10, 44);
            this.lblWorkerEmail.Name = "lblWorkerEmail";
            this.lblWorkerEmail.Size = new System.Drawing.Size(69, 20);
            this.lblWorkerEmail.TabIndex = 2;
            this.lblWorkerEmail.Text = "Email:";
            // 
            // txtWorkerEmail
            // 
            this.txtWorkerEmail.Location = new System.Drawing.Point(86, 42);
            this.txtWorkerEmail.Name = "txtWorkerEmail";
            this.txtWorkerEmail.Size = new System.Drawing.Size(215, 20);
            this.txtWorkerEmail.TabIndex = 3;
            // 
            // lblWorkerPhone
            // 
            this.lblWorkerPhone.Location = new System.Drawing.Point(10, 69);
            this.lblWorkerPhone.Name = "lblWorkerPhone";
            this.lblWorkerPhone.Size = new System.Drawing.Size(69, 20);
            this.lblWorkerPhone.TabIndex = 4;
            this.lblWorkerPhone.Text = "Телефон:";
            // 
            // txtWorkerPhone
            // 
            this.txtWorkerPhone.Location = new System.Drawing.Point(86, 67);
            this.txtWorkerPhone.Name = "txtWorkerPhone";
            this.txtWorkerPhone.Size = new System.Drawing.Size(215, 20);
            this.txtWorkerPhone.TabIndex = 5;
            // 
            // lblRegistration
            // 
            this.lblRegistration.Location = new System.Drawing.Point(10, 94);
            this.lblRegistration.Name = "lblRegistration";
            this.lblRegistration.Size = new System.Drawing.Size(86, 20);
            this.lblRegistration.TabIndex = 6;
            this.lblRegistration.Text = "Дата регистрации:";
            // 
            // dtpRegistration
            // 
            this.dtpRegistration.Location = new System.Drawing.Point(86, 92);
            this.dtpRegistration.Name = "dtpRegistration";
            this.dtpRegistration.Size = new System.Drawing.Size(215, 20);
            this.dtpRegistration.TabIndex = 7;
            // 
            // lblWorkerPosition
            // 
            this.lblWorkerPosition.Location = new System.Drawing.Point(10, 120);
            this.lblWorkerPosition.Name = "lblWorkerPosition";
            this.lblWorkerPosition.Size = new System.Drawing.Size(69, 20);
            this.lblWorkerPosition.TabIndex = 8;
            this.lblWorkerPosition.Text = "Должность:";
            // 
            // txtWorkerPosition
            // 
            this.txtWorkerPosition.Location = new System.Drawing.Point(86, 117);
            this.txtWorkerPosition.Name = "txtWorkerPosition";
            this.txtWorkerPosition.Size = new System.Drawing.Size(215, 20);
            this.txtWorkerPosition.TabIndex = 9;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(86, 156);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(86, 35);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "Сохранить";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(189, 156);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(86, 35);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // FormWorkerEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(326, 217);
            this.Controls.Add(this.lblWorkerName);
            this.Controls.Add(this.txtWorkerName);
            this.Controls.Add(this.lblWorkerEmail);
            this.Controls.Add(this.txtWorkerEmail);
            this.Controls.Add(this.lblWorkerPhone);
            this.Controls.Add(this.txtWorkerPhone);
            this.Controls.Add(this.lblRegistration);
            this.Controls.Add(this.dtpRegistration);
            this.Controls.Add(this.lblWorkerPosition);
            this.Controls.Add(this.txtWorkerPosition);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Name = "FormWorkerEdit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Редактирование сотрудника";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}