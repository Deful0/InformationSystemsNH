using System;
using System.Windows.Forms;
using NHibernate;
using NHibernate.Cfg;
using InformationSystemsNH.Entities;

namespace InformationSystemsNH.Forms
{
    public partial class FormRents : Form
    {
        private ISession _session;

        public FormRents()
        {
            InitializeComponent();

            var c = new Configuration();
            c.Configure();
            c.AddAssembly("InformationSystemsNH");
            _session = c.BuildSessionFactory().OpenSession();

            LoadData();

            btnAdd.Click += btnAdd_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
            btnBack.Click += btnBack_Click;

            // Подписываемся на событие CellFormatting
            dgvRents.CellFormatting += dgvRents_CellFormatting;
        }

        private void LoadData()
        {
            try
            {
                var rents = _session.QueryOver<Rent>().List();
                rentBindingSource.DataSource = rents;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        // Обработчик для заполнения связанных данных
        private void dgvRents_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Проверяем, что это не заголовок и есть данные
            if (e.RowIndex >= 0 && dgvRents.Rows[e.RowIndex].DataBoundItem is Rent rent)
            {
                // Заполняем колонку "Пользователь"
                if (dgvRents.Columns[e.ColumnIndex].Name == "user_nameColumn")
                {
                    e.Value = rent.user?.name ?? "";
                    e.FormattingApplied = true;
                }
                // Заполняем колонку "Книга"
                else if (dgvRents.Columns[e.ColumnIndex].Name == "book_nameColumn")
                {
                    e.Value = rent.book?.book_name ?? "";
                    e.FormattingApplied = true;
                }
                // Заполняем колонку "Сотрудник"
                else if (dgvRents.Columns[e.ColumnIndex].Name == "worker_nameColumn")
                {
                    e.Value = rent.worker?.name ?? "";
                    e.FormattingApplied = true;
                }
            }
        }

        private void RefreshData()
        {
            try
            {
                if (_session != null && _session.IsOpen)
                {
                    var rents = _session.QueryOver<Rent>().List();
                    rentBindingSource.DataSource = rents;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new FormRentEdit(_session);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var rent = rentBindingSource.Current as Rent;
            if (rent == null)
            {
                MessageBox.Show("Выберите запись аренды");
                return;
            }

            var form = new FormRentEdit(_session, rent.rent_id);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var rent = rentBindingSource.Current as Rent;
            if (rent == null)
            {
                MessageBox.Show("Выберите запись аренды");
                return;
            }

            if (MessageBox.Show($"Удалить запись аренды №{rent.rent_id}?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    _session.Delete(rent);
                    _session.Flush();
                    RefreshData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}");
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            try
            {
                rentBindingSource.EndEdit();
                if (_session != null && _session.IsOpen)
                {
                    _session.Flush();
                    _session.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при закрытии: {ex.Message}");
            }
            finally
            {
                this.Close();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (_session != null && _session.IsOpen)
            {
                _session.Close();
                _session.Dispose();
            }
        }
    }
}