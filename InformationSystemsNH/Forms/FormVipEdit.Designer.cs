using System.Windows.Forms;

namespace InformationSystemsNH.Forms
{
    partial class FormVipEdit
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtCardNumber;
        private System.Windows.Forms.NumericUpDown numDiscount;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblCardNumber;
        private System.Windows.Forms.Label lblDiscount;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtCardNumber = new System.Windows.Forms.TextBox();
            numDiscount = new System.Windows.Forms.NumericUpDown();
            btnSave = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            lblCardNumber = new System.Windows.Forms.Label();
            lblDiscount = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)numDiscount).BeginInit();
            SuspendLayout();

            // lblCardNumber
            lblCardNumber.Text = "Номер VIP карты:";
            lblCardNumber.Location = new System.Drawing.Point(12, 25);
            lblCardNumber.Size = new System.Drawing.Size(120, 25);

            // txtCardNumber
            txtCardNumber.Location = new System.Drawing.Point(140, 22);
            txtCardNumber.Size = new System.Drawing.Size(200, 23);

            // lblDiscount
            lblDiscount.Text = "Скидка (%):";
            lblDiscount.Location = new System.Drawing.Point(12, 55);
            lblDiscount.Size = new System.Drawing.Size(120, 25);

            // numDiscount
            numDiscount.Location = new System.Drawing.Point(140, 52);
            numDiscount.Size = new System.Drawing.Size(80, 23);
            numDiscount.Minimum = 0;
            numDiscount.Maximum = 100;

            // btnSave
            btnSave.Text = "Сохранить";
            btnSave.Location = new System.Drawing.Point(140, 100);
            btnSave.Size = new System.Drawing.Size(100, 40);
            btnSave.Click += btnSave_Click;

            // btnCancel
            btnCancel.Text = "Отмена";
            btnCancel.Location = new System.Drawing.Point(250, 100);
            btnCancel.Size = new System.Drawing.Size(100, 40);
            btnCancel.Click += btnCancel_Click;

            // Form
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(370, 170);
            Controls.Add(lblCardNumber);
            Controls.Add(txtCardNumber);
            Controls.Add(lblDiscount);
            Controls.Add(numDiscount);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Text = "VIP статус";
            StartPosition = FormStartPosition.CenterScreen;

            ((System.ComponentModel.ISupportInitialize)numDiscount).EndInit();
            ResumeLayout(false);
        }
    }
}