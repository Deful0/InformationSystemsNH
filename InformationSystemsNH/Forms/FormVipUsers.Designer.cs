using System.Windows.Forms;

namespace InformationSystemsNH.Forms
{
    partial class FormVipUsers
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvVipUsers;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblVipUsers;
        private System.Windows.Forms.Label lblUserInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dgvVipUsers = new System.Windows.Forms.DataGridView();
            this.useridDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.vipcardnumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.discountpercentDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.userDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.usernameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.vipUserBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblVipUsers = new System.Windows.Forms.Label();
            this.lblUserInfo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVipUsers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vipUserBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvVipUsers
            // 
            this.dgvVipUsers.AutoGenerateColumns = false;
            this.dgvVipUsers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.useridDataGridViewTextBoxColumn,
            this.vipcardnumberDataGridViewTextBoxColumn,
            this.discountpercentDataGridViewTextBoxColumn,
            this.userDataGridViewTextBoxColumn,
            this.usernameDataGridViewTextBoxColumn});
            this.dgvVipUsers.DataSource = this.vipUserBindingSource;
            this.dgvVipUsers.Location = new System.Drawing.Point(10, 39);
            this.dgvVipUsers.MultiSelect = false;
            this.dgvVipUsers.Name = "dgvVipUsers";
            this.dgvVipUsers.ReadOnly = true;
            this.dgvVipUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVipUsers.Size = new System.Drawing.Size(429, 303);
            this.dgvVipUsers.TabIndex = 1;
            // 
            // useridDataGridViewTextBoxColumn
            // 
            this.useridDataGridViewTextBoxColumn.DataPropertyName = "user_id";
            this.useridDataGridViewTextBoxColumn.HeaderText = "user_id";
            this.useridDataGridViewTextBoxColumn.Name = "useridDataGridViewTextBoxColumn";
            this.useridDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // vipcardnumberDataGridViewTextBoxColumn
            // 
            this.vipcardnumberDataGridViewTextBoxColumn.DataPropertyName = "vip_card_number";
            this.vipcardnumberDataGridViewTextBoxColumn.HeaderText = "vip_card_number";
            this.vipcardnumberDataGridViewTextBoxColumn.Name = "vipcardnumberDataGridViewTextBoxColumn";
            this.vipcardnumberDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // discountpercentDataGridViewTextBoxColumn
            // 
            this.discountpercentDataGridViewTextBoxColumn.DataPropertyName = "discount_percent";
            this.discountpercentDataGridViewTextBoxColumn.HeaderText = "discount_percent";
            this.discountpercentDataGridViewTextBoxColumn.Name = "discountpercentDataGridViewTextBoxColumn";
            this.discountpercentDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // userDataGridViewTextBoxColumn
            // 
            this.userDataGridViewTextBoxColumn.DataPropertyName = "user";
            this.userDataGridViewTextBoxColumn.HeaderText = "user";
            this.userDataGridViewTextBoxColumn.Name = "userDataGridViewTextBoxColumn";
            this.userDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // usernameDataGridViewTextBoxColumn
            // 
            this.usernameDataGridViewTextBoxColumn.DataPropertyName = "user_name";
            this.usernameDataGridViewTextBoxColumn.HeaderText = "user_name";
            this.usernameDataGridViewTextBoxColumn.Name = "usernameDataGridViewTextBoxColumn";
            this.usernameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // vipUserBindingSource
            // 
            this.vipUserBindingSource.DataSource = typeof(InformationSystemsNH.Entities.VipUser);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(454, 82);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(86, 35);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "Добавить VIP";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(454, 126);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(86, 35);
            this.btnEdit.TabIndex = 4;
            this.btnEdit.Text = "Изменить";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(454, 169);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(86, 35);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Text = "Снять VIP";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(454, 347);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(86, 35);
            this.btnBack.TabIndex = 6;
            this.btnBack.Text = "Назад";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lblVipUsers
            // 
            this.lblVipUsers.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblVipUsers.Location = new System.Drawing.Point(10, 13);
            this.lblVipUsers.Name = "lblVipUsers";
            this.lblVipUsers.Size = new System.Drawing.Size(86, 20);
            this.lblVipUsers.TabIndex = 0;
            this.lblVipUsers.Text = "VIP пользователи";
            // 
            // lblUserInfo
            // 
            this.lblUserInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUserInfo.Location = new System.Drawing.Point(454, 39);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(171, 26);
            this.lblUserInfo.TabIndex = 2;
            this.lblUserInfo.Text = "Выберите пользователя";
            // 
            // FormVipUsers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(643, 416);
            this.Controls.Add(this.lblVipUsers);
            this.Controls.Add(this.dgvVipUsers);
            this.Controls.Add(this.lblUserInfo);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnBack);
            this.Name = "FormVipUsers";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Управление VIP пользователями";
            ((System.ComponentModel.ISupportInitialize)(this.dgvVipUsers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vipUserBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        private BindingSource vipUserBindingSource;
        private DataGridViewTextBoxColumn useridDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn vipcardnumberDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn discountpercentDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn userDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn usernameDataGridViewTextBoxColumn;
    }
}