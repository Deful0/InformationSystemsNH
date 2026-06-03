using System;
using System.Windows.Forms;
using NHibernate;
using NHibernate.Cfg;
using InformationSystemsNH.Entities;

namespace InformationSystemsNH.Forms
{
    public partial class FormBooks : Form
    {
        private ISession _session;

        public FormBooks()
        {
            InitializeComponent();

            // Инициализация NHibernate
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
                // Получение данных из Базы
                var books = _session.QueryOver<Book>().List();
                bookBindingSource.DataSource = books;

                bookBindingSource.CurrentChanged += (s, e) =>
                {
                    var currentBook = bookBindingSource.Current as Book;
                    if (currentBook != null)
                    {
                        authorBindingSource.DataSource = currentBook.authors;
                    }
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new FormBookEdit(_session);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var book = bookBindingSource.Current as Book;
            if (book == null)
            {
                MessageBox.Show("Выберите книгу");
                return;
            }

            var form = new FormBookEdit(_session, book.book_id);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var book = bookBindingSource.Current as Book;
            if (book == null)
            {
                MessageBox.Show("Выберите книгу");
                return;
            }

            if (MessageBox.Show($"Удалить книгу '{book.book_name}'?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // Удаление данных из базы
                _session.Delete(book);
                _session.Flush(); // Синхронизация данный в опер. памяти с БД
                LoadData();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            bookBindingSource.EndEdit();
            _session.Flush();
            _session.Close();
            this.Close();
        }
    }
}