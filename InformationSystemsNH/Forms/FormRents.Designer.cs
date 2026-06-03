namespace InformationSystemsNH.Forms
{
    partial class FormRents
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dgvRents = new System.Windows.Forms.DataGridView();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.rentBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.rentidDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rentdateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.returndateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.user_nameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.book_nameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.worker_nameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRents)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rentBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvRents
            // 
            this.dgvRents.AllowUserToAddRows = false;
            this.dgvRents.AutoGenerateColumns = false;
            this.dgvRents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRents.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.rentidDataGridViewTextBoxColumn,
            this.rentdateDataGridViewTextBoxColumn,
            this.returndateDataGridViewTextBoxColumn,
            this.user_nameColumn,
            this.book_nameColumn,
            this.worker_nameColumn});
            this.dgvRents.DataSource = this.rentBindingSource;
            this.dgvRents.Location = new System.Drawing.Point(12, 12);
            this.dgvRents.MultiSelect = false;
            this.dgvRents.Name = "dgvRents";
            this.dgvRents.ReadOnly = true;
            this.dgvRents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRents.Size = new System.Drawing.Size(647, 303);
            this.dgvRents.TabIndex = 0;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(666, 13);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(122, 32);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(666, 62);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(122, 32);
            this.btnEdit.TabIndex = 2;
            this.btnEdit.Text = "Изменить";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(666, 114);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(122, 32);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "Удалить";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(666, 162);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(122, 32);
            this.btnBack.TabIndex = 4;
            this.btnBack.Text = "Назад";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // rentBindingSource
            // 
            this.rentBindingSource.DataSource = typeof(InformationSystemsNH.Entities.Rent);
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
            // user_nameColumn
            // 
            this.user_nameColumn.HeaderText = "Пользователь";
            this.user_nameColumn.Name = "user_nameColumn";
            this.user_nameColumn.ReadOnly = true;
            // 
            // book_nameColumn
            // 
            this.book_nameColumn.HeaderText = "Книга";
            this.book_nameColumn.Name = "book_nameColumn";
            this.book_nameColumn.ReadOnly = true;
            // 
            // worker_nameColumn
            // 
            this.worker_nameColumn.HeaderText = "Сотрудник";
            this.worker_nameColumn.Name = "worker_nameColumn";
            this.worker_nameColumn.ReadOnly = true;
            // 
            // FormRents
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 320);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dgvRents);
            this.Name = "FormRents";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormRents";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRents)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rentBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource rentBindingSource;
        private System.Windows.Forms.DataGridView dgvRents;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.DataGridViewTextBoxColumn rentidDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn rentdateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn returndateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn user_nameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn book_nameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn worker_nameColumn;
    }
}