using System.Windows.Forms;

namespace InformationSystemsNH.Forms
{
    partial class FormAuthorEdit
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtAuthorName;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblAuthorName;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtAuthorName = new System.Windows.Forms.TextBox();
            btnSave = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            lblAuthorName = new System.Windows.Forms.Label();

            SuspendLayout();

            // lblAuthorName
            lblAuthorName.Text = "Имя автора:";
            lblAuthorName.Location = new System.Drawing.Point(12, 25);
            lblAuthorName.Size = new System.Drawing.Size(100, 25);

            // txtAuthorName
            txtAuthorName.Location = new System.Drawing.Point(120, 22);
            txtAuthorName.Size = new System.Drawing.Size(250, 23);

            // btnSave
            btnSave.Text = "Сохранить";
            btnSave.Location = new System.Drawing.Point(120, 70);
            btnSave.Size = new System.Drawing.Size(100, 40);
            btnSave.Click += btnSave_Click;

            // btnCancel
            btnCancel.Text = "Отмена";
            btnCancel.Location = new System.Drawing.Point(240, 70);
            btnCancel.Size = new System.Drawing.Size(100, 40);
            btnCancel.Click += btnCancel_Click;

            // Form
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(400, 140);
            Controls.Add(lblAuthorName);
            Controls.Add(txtAuthorName);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Text = "Редактирование автора";
            StartPosition = FormStartPosition.CenterScreen;

            ResumeLayout(false);
        }
    }
}