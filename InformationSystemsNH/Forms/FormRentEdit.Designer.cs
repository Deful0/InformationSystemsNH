using System.Windows.Forms;

namespace InformationSystemsNH.Forms
{
    partial class FormRentEdit
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtRentId;
        private System.Windows.Forms.ComboBox comboBoxUser;
        private System.Windows.Forms.ComboBox comboBoxBook;
        private System.Windows.Forms.ComboBox comboBoxWorker;
        private System.Windows.Forms.DateTimePicker dateTimePickerRentDate;
        private System.Windows.Forms.CheckBox chkReturned;
        private System.Windows.Forms.DateTimePicker dateTimePickerReturnDate;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblRentId;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblBook;
        private System.Windows.Forms.Label lblWorker;
        private System.Windows.Forms.Label lblRentDate;
        private System.Windows.Forms.Label lblReturnDate;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblRentId = new System.Windows.Forms.Label();
            this.txtRentId = new System.Windows.Forms.TextBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.comboBoxUser = new System.Windows.Forms.ComboBox();
            this.lblBook = new System.Windows.Forms.Label();
            this.comboBoxBook = new System.Windows.Forms.ComboBox();
            this.lblWorker = new System.Windows.Forms.Label();
            this.comboBoxWorker = new System.Windows.Forms.ComboBox();
            this.lblRentDate = new System.Windows.Forms.Label();
            this.dateTimePickerRentDate = new System.Windows.Forms.DateTimePicker();
            this.chkReturned = new System.Windows.Forms.CheckBox();
            this.lblReturnDate = new System.Windows.Forms.Label();
            this.dateTimePickerReturnDate = new System.Windows.Forms.DateTimePicker();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblRentId
            this.lblRentId.Location = new System.Drawing.Point(12, 15);
            this.lblRentId.Size = new System.Drawing.Size(80, 25);
            this.lblRentId.Text = "ID аренды:";

            // txtRentId
            this.txtRentId.Location = new System.Drawing.Point(100, 12);
            this.txtRentId.Size = new System.Drawing.Size(100, 23);
            this.txtRentId.ReadOnly = true;

            // lblUser
            this.lblUser.Location = new System.Drawing.Point(12, 50);
            this.lblUser.Size = new System.Drawing.Size(80, 25);
            this.lblUser.Text = "Пользователь:";

            // comboBoxUser
            this.comboBoxUser.Location = new System.Drawing.Point(100, 47);
            this.comboBoxUser.Size = new System.Drawing.Size(250, 23);

            // lblBook
            this.lblBook.Location = new System.Drawing.Point(12, 85);
            this.lblBook.Size = new System.Drawing.Size(80, 25);
            this.lblBook.Text = "Книга:";

            // comboBoxBook
            this.comboBoxBook.Location = new System.Drawing.Point(100, 82);
            this.comboBoxBook.Size = new System.Drawing.Size(250, 23);

            // lblWorker
            this.lblWorker.Location = new System.Drawing.Point(12, 120);
            this.lblWorker.Size = new System.Drawing.Size(80, 25);
            this.lblWorker.Text = "Сотрудник:";

            // comboBoxWorker
            this.comboBoxWorker.Location = new System.Drawing.Point(100, 117);
            this.comboBoxWorker.Size = new System.Drawing.Size(250, 23);

            // lblRentDate
            this.lblRentDate.Location = new System.Drawing.Point(12, 155);
            this.lblRentDate.Size = new System.Drawing.Size(80, 25);
            this.lblRentDate.Text = "Дата выдачи:";

            // dateTimePickerRentDate
            this.dateTimePickerRentDate.Location = new System.Drawing.Point(100, 152);
            this.dateTimePickerRentDate.Size = new System.Drawing.Size(200, 23);

            // chkReturned
            this.chkReturned.Location = new System.Drawing.Point(12, 185);
            this.chkReturned.Size = new System.Drawing.Size(150, 25);
            this.chkReturned.Text = "Книга возвращена";
            this.chkReturned.CheckedChanged += this.chkReturned_CheckedChanged;

            // lblReturnDate
            this.lblReturnDate.Location = new System.Drawing.Point(12, 220);
            this.lblReturnDate.Size = new System.Drawing.Size(80, 25);
            this.lblReturnDate.Text = "Дата возврата:";
            this.lblReturnDate.Enabled = false;

            // dateTimePickerReturnDate
            this.dateTimePickerReturnDate.Location = new System.Drawing.Point(100, 217);
            this.dateTimePickerReturnDate.Size = new System.Drawing.Size(200, 23);
            this.dateTimePickerReturnDate.Enabled = false;

            // btnSave
            this.btnSave.Location = new System.Drawing.Point(100, 260);
            this.btnSave.Size = new System.Drawing.Size(100, 40);
            this.btnSave.Text = "Сохранить";
            this.btnSave.Click += this.btnSave_Click;

            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(220, 260);
            this.btnCancel.Size = new System.Drawing.Size(100, 40);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Click += this.btnCancel_Click;

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(380, 330);
            this.Controls.Add(this.lblRentId);
            this.Controls.Add(this.txtRentId);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.comboBoxUser);
            this.Controls.Add(this.lblBook);
            this.Controls.Add(this.comboBoxBook);
            this.Controls.Add(this.lblWorker);
            this.Controls.Add(this.comboBoxWorker);
            this.Controls.Add(this.lblRentDate);
            this.Controls.Add(this.dateTimePickerRentDate);
            this.Controls.Add(this.chkReturned);
            this.Controls.Add(this.lblReturnDate);
            this.Controls.Add(this.dateTimePickerReturnDate);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Text = "Редактирование аренды";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
        }
    }
}