using System.Windows.Forms;

namespace InformationSystemsNH.Forms
{
    partial class FormAuthorSelect
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvAuthors;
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

            SuspendLayout();

            // dgvAuthors
            dgvAuthors = new System.Windows.Forms.DataGridView();
            dgvAuthors.Location = new System.Drawing.Point(12, 12);
            dgvAuthors.Size = new System.Drawing.Size(400, 250);
            dgvAuthors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvAuthors.MultiSelect = false;
            dgvAuthors.ReadOnly = true;
            dgvAuthors.AutoGenerateColumns = true;

            // btnSelect
            btnSelect = new System.Windows.Forms.Button();
            btnSelect.Text = "Выбрать";
            btnSelect.Location = new System.Drawing.Point(420, 12);
            btnSelect.Size = new System.Drawing.Size(100, 40);
            btnSelect.Click += btnSelect_Click;

            // btnCancel
            btnCancel = new System.Windows.Forms.Button();
            btnCancel.Text = "Отмена";
            btnCancel.Location = new System.Drawing.Point(420, 60);
            btnCancel.Size = new System.Drawing.Size(100, 40);
            btnCancel.Click += btnCancel_Click;

            // Form
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(540, 280);
            Controls.Add(dgvAuthors);
            Controls.Add(btnSelect);
            Controls.Add(btnCancel);
            Text = "Выбор автора";
            StartPosition = FormStartPosition.CenterScreen;

            ResumeLayout(false);
        }
    }
}