using System;
using System.Windows.Forms;
using NHibernate;
using NHibernate.Cfg;
using InformationSystemsNH.Entities;

namespace InformationSystemsNH.Forms
{
    public partial class FormAuthors : Form
    {
        private ISession _session;

        public FormAuthors()
        {
            InitializeComponent();

            var c = new Configuration();
            c.Configure();
            c.AddAssembly("InformationSystemsNH");
            _session = c.BuildSessionFactory().OpenSession();

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var authors = _session.QueryOver<Author>().List();
                authorBindingSource.DataSource = authors;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new FormAuthorEdit(_session);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var author = authorBindingSource.Current as Author;
            if (author == null)
            {
                MessageBox.Show("Выберите автора");
                return;
            }

            var form = new FormAuthorEdit(_session, author.author_id);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var author = authorBindingSource.Current as Author;
            if (author == null)
            {
                MessageBox.Show("Выберите автора");
                return;
            }

            if (MessageBox.Show($"Удалить автора '{author.author_name}'?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _session.Delete(author);
                _session.Flush();
                LoadData();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            authorBindingSource.EndEdit();
            _session.Flush();
            _session.Close();
            this.Close();
        }
    }
}