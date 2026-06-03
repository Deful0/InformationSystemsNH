using System.Windows.Forms;

namespace InformationSystemsNH.Forms
{
    partial class FormBookEdit
    {
        private System.ComponentModel.IContainer components = null;

        // Controls
        private System.Windows.Forms.TextBox txtBookName;
        private System.Windows.Forms.TextBox txtIsbn;
        private System.Windows.Forms.NumericUpDown numYear;
        private System.Windows.Forms.CheckBox chkAvailable;
        private System.Windows.Forms.DataGridView dgvAuthors;
        private System.Windows.Forms.Button btnAddAuthor;
        private System.Windows.Forms.Button btnRemoveAuthor;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblBookName;
        private System.Windows.Forms.Label lblIsbn;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.Label lblAuthors;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtBookName = new System.Windows.Forms.TextBox();
            txtIsbn = new System.Windows.Forms.TextBox();
            numYear = new System.Windows.Forms.NumericUpDown();
            chkAvailable = new System.Windows.Forms.CheckBox();
            dgvAuthors = new System.Windows.Forms.DataGridView();
            btnAddAuthor = new System.Windows.Forms.Button();
            btnRemoveAuthor = new System.Windows.Forms.Button();
            btnSave = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            lblBookName = new System.Windows.Forms.Label();
            lblIsbn = new System.Windows.Forms.Label();
            lblYear = new System.Windows.Forms.Label();
            lblAuthors = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)numYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAuthors).BeginInit();
            SuspendLayout();

            // lblBookName
            lblBookName.AutoSize = true;
            lblBookName.Text = "Название:";
            lblBookName.Location = new System.Drawing.Point(12, 15);

            // txtBookName
            txtBookName.Location = new System.Drawing.Point(120, 12);
            txtBookName.Size = new System.Drawing.Size(300, 23);

            // lblIsbn
            lblIsbn.AutoSize = true;
            lblIsbn.Text = "ISBN:";
            lblIsbn.Location = new System.Drawing.Point(12, 45);

            // txtIsbn
            txtIsbn.Location = new System.Drawing.Point(120, 42);
            txtIsbn.Size = new System.Drawing.Size(200, 23);

            // lblYear
            lblYear.AutoSize = true;
            lblYear.Text = "Год:";
            lblYear.Location = new System.Drawing.Point(12, 75);

            // numYear
            numYear.Location = new System.Drawing.Point(120, 72);
            numYear.Size = new System.Drawing.Size(80, 23);
            numYear.Maximum = 2026;
            numYear.Minimum = 1800;

            // chkAvailable
            chkAvailable.AutoSize = true;
            chkAvailable.Text = "В наличии";
            chkAvailable.Location = new System.Drawing.Point(120, 102);

            // lblAuthors
            lblAuthors.AutoSize = true;
            lblAuthors.Text = "Авторы:";
            lblAuthors.Location = new System.Drawing.Point(12, 135);

            // dgvAuthors
            dgvAuthors.Location = new System.Drawing.Point(12, 155);
            dgvAuthors.Size = new System.Drawing.Size(400, 150);
            dgvAuthors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvAuthors.MultiSelect = false;
            dgvAuthors.ReadOnly = true;
            dgvAuthors.AutoGenerateColumns = true;

            // btnAddAuthor
            btnAddAuthor.Text = "Добавить автора";
            btnAddAuthor.Location = new System.Drawing.Point(420, 155);
            btnAddAuthor.Size = new System.Drawing.Size(120, 30);

            // btnRemoveAuthor
            btnRemoveAuthor.Text = "Удалить автора";
            btnRemoveAuthor.Location = new System.Drawing.Point(420, 195);
            btnRemoveAuthor.Size = new System.Drawing.Size(120, 30);

            // btnSave
            btnSave.Text = "Сохранить";
            btnSave.Location = new System.Drawing.Point(120, 320);
            btnSave.Size = new System.Drawing.Size(100, 40);

            // btnCancel
            btnCancel.Text = "Отмена";
            btnCancel.Location = new System.Drawing.Point(240, 320);
            btnCancel.Size = new System.Drawing.Size(100, 40);

            // Form
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(560, 380);
            Controls.Add(lblBookName);
            Controls.Add(txtBookName);
            Controls.Add(lblIsbn);
            Controls.Add(txtIsbn);
            Controls.Add(lblYear);
            Controls.Add(numYear);
            Controls.Add(chkAvailable);
            Controls.Add(lblAuthors);
            Controls.Add(dgvAuthors);
            Controls.Add(btnAddAuthor);
            Controls.Add(btnRemoveAuthor);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Text = "Редактирование книги";
            StartPosition = FormStartPosition.CenterScreen;

            btnAddAuthor.Click += btnAddAuthor_Click;
            btnRemoveAuthor.Click += btnRemoveAuthor_Click;
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;

            ((System.ComponentModel.ISupportInitialize)numYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAuthors).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}