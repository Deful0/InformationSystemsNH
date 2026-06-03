using System;
using System.Windows.Forms;
using NHibernate;
using InformationSystemsNH.Entities;

namespace InformationSystemsNH.Forms
{
    public partial class FormAuthorEdit : Form
    {
        private ISession _session;
        private int _authorId;
        private Author _author;

        public FormAuthorEdit(ISession session, int authorId = 0)
        {
            InitializeComponent();
            _session = session;
            _authorId = authorId;

            if (_authorId > 0)
                LoadAuthor();
            else
                CreateNewAuthor();
        }

        private void LoadAuthor()
        {
            _author = _session.Get<Author>(_authorId);
            if (_author == null)
            {
                MessageBox.Show("Автор не найден");
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            txtAuthorName.Text = _author.author_name;
        }

        private void CreateNewAuthor()
        {
            _author = new Author();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAuthorName.Text))
            {
                MessageBox.Show("Введите имя автора");
                return;
            }

            _author.author_name = txtAuthorName.Text;

            _session.SaveOrUpdate(_author);
            _session.Flush();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}