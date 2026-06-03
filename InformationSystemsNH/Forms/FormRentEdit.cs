using System;
using System.Windows.Forms;
using NHibernate;
using InformationSystemsNH.Entities;

namespace InformationSystemsNH.Forms
{
    public partial class FormRentEdit : Form
    {
        private ISession _session;
        private int _rentId;
        private Rent _rent;

        public FormRentEdit(ISession session, int rentId = 0)
        {
            InitializeComponent();
            _session = session;
            _rentId = rentId;

            LoadComboBoxes();

            if (_rentId > 0)
                LoadRent();
            else
                CreateNewRent();
        }

        private void CreateNewRent()
        {
            _rent = new Rent
            {
                rent_date = DateTime.Now,
                return_date = null
            };
            txtRentId.Text = "(Новая)";
            txtRentId.Enabled = false;
        }

        private void chkReturned_CheckedChanged(object sender, EventArgs e)
        {
            dateTimePickerReturnDate.Enabled = chkReturned.Checked;
            if (chkReturned.Checked && dateTimePickerReturnDate.Value == dateTimePickerRentDate.Value)
            {
                dateTimePickerReturnDate.Value = DateTime.Now;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (comboBoxUser.SelectedValue == null)
            {
                MessageBox.Show("Выберите пользователя");
                return;
            }
            if (comboBoxBook.SelectedValue == null)
            {
                MessageBox.Show("Выберите книгу");
                return;
            }
            if (comboBoxWorker.SelectedValue == null)
            {
                MessageBox.Show("Выберите сотрудника");
                return;
            }

            _rent.user = _session.Get<User>((int)comboBoxUser.SelectedValue);
            _rent.book = _session.Get<Book>((int)comboBoxBook.SelectedValue);
            _rent.worker = _session.Get<Worker>((int)comboBoxWorker.SelectedValue);
            _rent.rent_date = dateTimePickerRentDate.Value;

            if (chkReturned.Checked)
            {
                _rent.return_date = dateTimePickerReturnDate.Value;
            }
            else
            {
                _rent.return_date = null;
            }

            _session.SaveOrUpdate(_rent);
            _session.Flush();

            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
        private void LoadRent()
        {
            _rent = _session.Get<Rent>(_rentId);
            if (_rent == null)
            {
                MessageBox.Show("Запись аренды не найдена");
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            txtRentId.Text = _rent.rent_id.ToString();
            txtRentId.Enabled = false;

            comboBoxUser.SelectedValue = _rent.user?.id;
            comboBoxBook.SelectedValue = _rent.book?.book_id;
            comboBoxWorker.SelectedValue = _rent.worker?.id;
            dateTimePickerRentDate.Value = _rent.rent_date;

            if (_rent.return_date.HasValue)
            {
                chkReturned.Checked = true;
                dateTimePickerReturnDate.Value = _rent.return_date.Value;
                dateTimePickerReturnDate.Enabled = true;
            }
            else
            {
                chkReturned.Checked = false;
                dateTimePickerReturnDate.Enabled = false;
            }
        }
        private void LoadComboBoxes()
        {
            // Загрузка пользователей
            var users = _session.QueryOver<User>().List();
            comboBoxUser.DataSource = users;
            comboBoxUser.DisplayMember = "name";
            comboBoxUser.ValueMember = "id";
            comboBoxUser.DropDownStyle = ComboBoxStyle.DropDownList;

            // Загрузка книг
            var books = _session.QueryOver<Book>().List();
            comboBoxBook.DataSource = books;
            comboBoxBook.DisplayMember = "book_name";
            comboBoxBook.ValueMember = "book_id";
            comboBoxBook.DropDownStyle = ComboBoxStyle.DropDownList;

            // Загрузка сотрудников
            var workers = _session.QueryOver<Worker>().List();
            comboBoxWorker.DataSource = workers;
            comboBoxWorker.DisplayMember = "name";
            comboBoxWorker.ValueMember = "id";
            comboBoxWorker.DropDownStyle = ComboBoxStyle.DropDownList;
        }
    }
}