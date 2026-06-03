using System.Windows.Forms;

namespace InformationSystemsNH.Forms
{
    partial class FormUserEdit
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.TextBox txtUserEmail;
        private System.Windows.Forms.TextBox txtUserPhone;
        private System.Windows.Forms.DateTimePicker dtpRegistration;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserEmail;
        private System.Windows.Forms.Label lblUserPhone;
        private System.Windows.Forms.Label lblRegistration;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtUserName = new System.Windows.Forms.TextBox();
            txtUserEmail = new System.Windows.Forms.TextBox();
            txtUserPhone = new System.Windows.Forms.TextBox();
            dtpRegistration = new System.Windows.Forms.DateTimePicker();
            btnSave = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            lblUserName = new System.Windows.Forms.Label();
            lblUserEmail = new System.Windows.Forms.Label();
            lblUserPhone = new System.Windows.Forms.Label();
            lblRegistration = new System.Windows.Forms.Label();

            SuspendLayout();

            // lblUserName
            lblUserName.Text = "Имя:";
            lblUserName.Location = new System.Drawing.Point(12, 25);
            lblUserName.Size = new System.Drawing.Size(100, 25);

            // txtUserName
            txtUserName.Location = new System.Drawing.Point(120, 22);
            txtUserName.Size = new System.Drawing.Size(250, 23);

            // lblUserEmail
            lblUserEmail.Text = "Email:";
            lblUserEmail.Location = new System.Drawing.Point(12, 55);
            lblUserEmail.Size = new System.Drawing.Size(100, 25);

            // txtUserEmail
            txtUserEmail.Location = new System.Drawing.Point(120, 52);
            txtUserEmail.Size = new System.Drawing.Size(250, 23);

            // lblUserPhone
            lblUserPhone.Text = "Телефон:";
            lblUserPhone.Location = new System.Drawing.Point(12, 85);
            lblUserPhone.Size = new System.Drawing.Size(100, 25);

            // txtUserPhone
            txtUserPhone.Location = new System.Drawing.Point(120, 82);
            txtUserPhone.Size = new System.Drawing.Size(250, 23);

            // lblRegistration
            lblRegistration.Text = "Дата регистрации:";
            lblRegistration.Location = new System.Drawing.Point(12, 115);
            lblRegistration.Size = new System.Drawing.Size(100, 25);

            // dtpRegistration
            dtpRegistration.Location = new System.Drawing.Point(120, 112);
            dtpRegistration.Size = new System.Drawing.Size(250, 23);

            // btnSave
            btnSave.Text = "Сохранить";
            btnSave.Location = new System.Drawing.Point(120, 160);
            btnSave.Size = new System.Drawing.Size(100, 40);
            btnSave.Click += btnSave_Click;

            // btnCancel
            btnCancel.Text = "Отмена";
            btnCancel.Location = new System.Drawing.Point(240, 160);
            btnCancel.Size = new System.Drawing.Size(100, 40);
            btnCancel.Click += btnCancel_Click;

            // Form
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(400, 230);
            Controls.Add(lblUserName);
            Controls.Add(txtUserName);
            Controls.Add(lblUserEmail);
            Controls.Add(txtUserEmail);
            Controls.Add(lblUserPhone);
            Controls.Add(txtUserPhone);
            Controls.Add(lblRegistration);
            Controls.Add(dtpRegistration);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Text = "Редактирование пользователя";
            StartPosition = FormStartPosition.CenterScreen;

            ResumeLayout(false);
        }
    }
}