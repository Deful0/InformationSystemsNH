using System;
using System.Linq;
using System.Windows.Forms;
using NHibernate;
using InformationSystemsNH.Entities;

namespace InformationSystemsNH.Forms
{
    public partial class FormBookEdit : Form
    {
        private ISession _session;
        private int _bookId;
        private Book _book;

        public FormBookEdit(ISession session, int bookId = 0)
        {
            InitializeComponent();
            _session = session;
            _bookId = bookId;

            if (_bookId > 0)
                LoadBook();
            else
                CreateNewBook();
        }

        private void LoadBook()
        {
            _book = _session.Get<Book>(_bookId);
            if (_book == null)
            {
                MessageBox.Show("Книга не найдена");
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            txtBookName.Text = _book.book_name;
            txtIsbn.Text = _book.book_isbn;
            numYear.Value = _book.book_year;
            chkAvailable.Checked = _book.book_available;

            // Загружаем авторов
            var bindingSource = new BindingSource();
            bindingSource.DataSource = _book.authors;
            dgvAuthors.DataSource = bindingSource;
        }

        private void CreateNewBook()
        {
            _book = new Book
            {
                book_available = true,
                authors = new System.Collections.Generic.List<Author>()
            };
            var bindingSource = new BindingSource();
            bindingSource.DataSource = _book.authors;
            dgvAuthors.DataSource = bindingSource;
        }

        private void btnAddAuthor_Click(object sender, EventArgs e)
        {
            var form = new FormAuthorSelect(_session);
            if (form.ShowDialog() == DialogResult.OK && form.SelectedAuthor != null)
            {
                if (!_book.authors.Contains(form.SelectedAuthor))
                {
                    _book.authors.Add(form.SelectedAuthor);
                    ((BindingSource)dgvAuthors.DataSource).ResetBindings(false);
                }
            }
        }

        private void btnRemoveAuthor_Click(object sender, EventArgs e)
        {
            if (dgvAuthors.CurrentRow != null)
            {
                var author = dgvAuthors.CurrentRow.DataBoundItem as Author;
                if (author != null)
                {
                    _book.authors.Remove(author);
                    ((BindingSource)dgvAuthors.DataSource).ResetBindings(false);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBookName.Text))
            {
                MessageBox.Show("Введите название книги");
                return;
            }

            _book.book_name = txtBookName.Text;
            _book.book_isbn = txtIsbn.Text;
            _book.book_year = (int)numYear.Value;
            _book.book_available = chkAvailable.Checked;

            using (var transaction = _session.BeginTransaction())
            {
                // Сохранение объекта в базу
                _session.SaveOrUpdate(_book);
                transaction.Commit(); 
            }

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