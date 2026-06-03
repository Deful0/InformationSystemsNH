using System.Windows.Forms;

namespace InformationSystemsNH.Forms
{
    partial class FormUsers
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.DataGridView dgvRents;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnMakeVip;
        private System.Windows.Forms.Button btnRemoveVip;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblUsers;
        private System.Windows.Forms.Label lblRents;
        private System.Windows.Forms.Label lblVipStatus;
        private System.Windows.Forms.Button btnAddRent;
        private System.Windows.Forms.Button btnEditRent;
        private System.Windows.Forms.Button btnDeleteRent;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.idDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.emailDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.phoneDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.registrationdateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.userBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dgvRents = new System.Windows.Forms.DataGridView();
            this.rentBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnMakeVip = new System.Windows.Forms.Button();
            this.btnRemoveVip = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblUsers = new System.Windows.Forms.Label();
            this.lblRents = new System.Windows.Forms.Label();
            this.lblVipStatus = new System.Windows.Forms.Label();
            this.btnAddRent = new System.Windows.Forms.Button();
            this.btnEditRent = new System.Windows.Forms.Button();
            this.btnDeleteRent = new System.Windows.Forms.Button();
            this.rentidDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rentdateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.returndateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.userBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRents)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rentBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvUsers
            // 
            this.dgvUsers.AutoGenerateColumns = false;
            this.dgvUsers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idDataGridViewTextBoxColumn,
            this.nameDataGridViewTextBoxColumn,
            this.emailDataGridViewTextBoxColumn,
            this.phoneDataGridViewTextBoxColumn,
            this.registrationdateDataGridViewTextBoxColumn});
            this.dgvUsers.DataSource = this.userBindingSource;
            this.dgvUsers.Location = new System.Drawing.Point(10, 39);
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(429, 217);
            this.dgvUsers.TabIndex = 1;
            // 
            // idDataGridViewTextBoxColumn
            // 
            this.idDataGridViewTextBoxColumn.DataPropertyName = "id";
            this.idDataGridViewTextBoxColumn.HeaderText = "id";
            this.idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            this.idDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // nameDataGridViewTextBoxColumn
            // 
            this.nameDataGridViewTextBoxColumn.DataPropertyName = "name";
            this.nameDataGridViewTextBoxColumn.HeaderText = "name";
            this.nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            this.nameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // emailDataGridViewTextBoxColumn
            // 
            this.emailDataGridViewTextBoxColumn.DataPropertyName = "email";
            this.emailDataGridViewTextBoxColumn.HeaderText = "email";
            this.emailDataGridViewTextBoxColumn.Name = "emailDataGridViewTextBoxColumn";
            this.emailDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // phoneDataGridViewTextBoxColumn
            // 
            this.phoneDataGridViewTextBoxColumn.DataPropertyName = "phone";
            this.phoneDataGridViewTextBoxColumn.HeaderText = "phone";
            this.phoneDataGridViewTextBoxColumn.Name = "phoneDataGridViewTextBoxColumn";
            this.phoneDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // registrationdateDataGridViewTextBoxColumn
            // 
            this.registrationdateDataGridViewTextBoxColumn.DataPropertyName = "registration_date";
            this.registrationdateDataGridViewTextBoxColumn.HeaderText = "registration_date";
            this.registrationdateDataGridViewTextBoxColumn.Name = "registrationdateDataGridViewTextBoxColumn";
            this.registrationdateDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // userBindingSource
            // 
            this.userBindingSource.DataSource = typeof(InformationSystemsNH.Entities.User);
            // 
            // dgvRents
            // 
            this.dgvRents.AutoGenerateColumns = false;
            this.dgvRents.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.rentidDataGridViewTextBoxColumn,
            this.rentdateDataGridViewTextBoxColumn,
            this.returndateDataGridViewTextBoxColumn});
            this.dgvRents.DataSource = this.rentBindingSource;
            this.dgvRents.Location = new System.Drawing.Point(10, 290);
            this.dgvRents.Name = "dgvRents";
            this.dgvRents.ReadOnly = true;
            this.dgvRents.Size = new System.Drawing.Size(429, 130);
            this.dgvRents.TabIndex = 3;
            // 
            // rentBindingSource
            // 
            this.rentBindingSource.DataSource = typeof(InformationSystemsNH.Entities.Rent);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(454, 82);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(86, 35);
            this.btnAdd.TabIndex = 5;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(454, 126);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(86, 35);
            this.btnEdit.TabIndex = 6;
            this.btnEdit.Text = "Изменить";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(454, 169);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(86, 35);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Text = "Удалить";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnMakeVip
            // 
            this.btnMakeVip.Location = new System.Drawing.Point(454, 225);
            this.btnMakeVip.Name = "btnMakeVip";
            this.btnMakeVip.Size = new System.Drawing.Size(86, 35);
            this.btnMakeVip.TabIndex = 8;
            this.btnMakeVip.Text = "Сделать VIP";
            this.btnMakeVip.Click += new System.EventHandler(this.btnMakeVip_Click);
            // 
            // btnRemoveVip
            // 
            this.btnRemoveVip.Enabled = false;
            this.btnRemoveVip.Location = new System.Drawing.Point(549, 225);
            this.btnRemoveVip.Name = "btnRemoveVip";
            this.btnRemoveVip.Size = new System.Drawing.Size(86, 35);
            this.btnRemoveVip.TabIndex = 9;
            this.btnRemoveVip.Text = "Снять VIP";
            this.btnRemoveVip.Click += new System.EventHandler(this.btnRemoveVip_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(454, 386);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(86, 35);
            this.btnBack.TabIndex = 10;
            this.btnBack.Text = "Назад";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lblUsers
            // 
            this.lblUsers.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUsers.Location = new System.Drawing.Point(10, 13);
            this.lblUsers.Name = "lblUsers";
            this.lblUsers.Size = new System.Drawing.Size(86, 20);
            this.lblUsers.TabIndex = 0;
            this.lblUsers.Text = "Пользователи";
            // 
            // lblRents
            // 
            this.lblRents.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRents.Location = new System.Drawing.Point(10, 269);
            this.lblRents.Name = "lblRents";
            this.lblRents.Size = new System.Drawing.Size(86, 20);
            this.lblRents.TabIndex = 2;
            this.lblRents.Text = "Аренда книг";
            // 
            // lblVipStatus
            // 
            this.lblVipStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblVipStatus.Location = new System.Drawing.Point(454, 39);
            this.lblVipStatus.Name = "lblVipStatus";
            this.lblVipStatus.Size = new System.Drawing.Size(171, 26);
            this.lblVipStatus.TabIndex = 4;
            this.lblVipStatus.Text = "VIP статус: нет";
            // 
            // btnAddRent
            // 
            this.btnAddRent.Location = new System.Drawing.Point(0, 0);
            this.btnAddRent.Name = "btnAddRent";
            this.btnAddRent.Size = new System.Drawing.Size(75, 23);
            this.btnAddRent.TabIndex = 11;
            // 
            // btnEditRent
            // 
            this.btnEditRent.Location = new System.Drawing.Point(0, 0);
            this.btnEditRent.Name = "btnEditRent";
            this.btnEditRent.Size = new System.Drawing.Size(75, 23);
            this.btnEditRent.TabIndex = 12;
            // 
            // btnDeleteRent
            // 
            this.btnDeleteRent.Location = new System.Drawing.Point(0, 0);
            this.btnDeleteRent.Name = "btnDeleteRent";
            this.btnDeleteRent.Size = new System.Drawing.Size(75, 23);
            this.btnDeleteRent.TabIndex = 13;
            // 
            // rentidDataGridViewTextBoxColumn
            // 
            this.rentidDataGridViewTextBoxColumn.DataPropertyName = "rent_id";
            this.rentidDataGridViewTextBoxColumn.HeaderText = "rent_id";
            this.rentidDataGridViewTextBoxColumn.Name = "rentidDataGridViewTextBoxColumn";
            this.rentidDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // rentdateDataGridViewTextBoxColumn
            // 
            this.rentdateDataGridViewTextBoxColumn.DataPropertyName = "rent_date";
            this.rentdateDataGridViewTextBoxColumn.HeaderText = "rent_date";
            this.rentdateDataGridViewTextBoxColumn.Name = "rentdateDataGridViewTextBoxColumn";
            this.rentdateDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // returndateDataGridViewTextBoxColumn
            // 
            this.returndateDataGridViewTextBoxColumn.DataPropertyName = "return_date";
            this.returndateDataGridViewTextBoxColumn.HeaderText = "return_date";
            this.returndateDataGridViewTextBoxColumn.Name = "returndateDataGridViewTextBoxColumn";
            this.returndateDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // FormUsers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(643, 451);
            this.Controls.Add(this.lblUsers);
            this.Controls.Add(this.dgvUsers);
            this.Controls.Add(this.lblRents);
            this.Controls.Add(this.dgvRents);
            this.Controls.Add(this.lblVipStatus);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnMakeVip);
            this.Controls.Add(this.btnRemoveVip);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnAddRent);
            this.Controls.Add(this.btnEditRent);
            this.Controls.Add(this.btnDeleteRent);
            this.Name = "FormUsers";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Управление пользователями";
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.userBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRents)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rentBindingSource)).EndInit();
            this.ResumeLayout(false);

        }
        private BindingSource userBindingSource;
        private BindingSource rentBindingSource;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn emailDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn phoneDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn registrationdateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn rentidDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn rentdateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn returndateDataGridViewTextBoxColumn;
    }
}