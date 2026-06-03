using System.Windows.Forms;

namespace InformationSystemsNH.Forms
{
    partial class FormUserSelect
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvUsers = new System.Windows.Forms.DataGridView();
            btnSelect = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();

            // dgvUsers
            dgvUsers.Location = new System.Drawing.Point(12, 12);
            dgvUsers.Size = new System.Drawing.Size(400, 300);
            dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.MultiSelect = false;
            dgvUsers.ReadOnly = true;
            dgvUsers.AutoGenerateColumns = true;

            // btnSelect
            btnSelect.Text = "Выбрать";
            btnSelect.Location = new System.Drawing.Point(420, 12);
            btnSelect.Size = new System.Drawing.Size(100, 40);
            btnSelect.Click += btnSelect_Click;

            // btnCancel
            btnCancel.Text = "Отмена";
            btnCancel.Location = new System.Drawing.Point(420, 60);
            btnCancel.Size = new System.Drawing.Size(100, 40);
            btnCancel.Click += btnCancel_Click;

            // Form
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(540, 330);
            Controls.Add(dgvUsers);
            Controls.Add(btnSelect);
            Controls.Add(btnCancel);
            Text = "Выбор пользователя";
            StartPosition = FormStartPosition.CenterScreen;

            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
        }
    }
}