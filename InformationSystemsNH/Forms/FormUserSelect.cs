using System;
using System.Windows.Forms;
using NHibernate;
using InformationSystemsNH.Entities;

namespace InformationSystemsNH.Forms
{
    public partial class FormUserSelect : Form
    {
        private ISession _session;
        public User SelectedUser { get; private set; }

        public FormUserSelect(ISession session)
        {
            InitializeComponent();
            _session = session;
            LoadUsers();
        }

        private void LoadUsers()
        {
            var users = _session.QueryOver<User>().List();
            dgvUsers.DataSource = users;

            // Скрываем ненужные колонки
            if (dgvUsers.Columns.Contains("rents"))
                dgvUsers.Columns["rents"].Visible = false;
            if (dgvUsers.Columns.Contains("vip_user"))
                dgvUsers.Columns["vip_user"].Visible = false;
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
                SelectedUser = dgvUsers.CurrentRow.DataBoundItem as User;
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}