using System;
using System.Windows.Forms;
using NHibernate;
using InformationSystemsNH.Entities;

namespace InformationSystemsNH.Forms
{
    public partial class FormAuthorSelect : Form
    {
        private ISession _session;
        public Author SelectedAuthor { get; private set; }

        public FormAuthorSelect(ISession session)
        {
            _session = session;
            InitializeComponent();

            LoadAuthors();
        }

        private void LoadAuthors()
        {
            try
            {
                if (_session == null)
                {
                    MessageBox.Show("Сессия NHibernate не инициализирована");
                    return;
                }

                var authors = _session.QueryOver<Author>().List();
                dgvAuthors.DataSource = authors;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки авторов: {ex.Message}");
            }
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dgvAuthors.CurrentRow != null)
            {
                SelectedAuthor = dgvAuthors.CurrentRow.DataBoundItem as Author;
                if (SelectedAuthor != null)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}