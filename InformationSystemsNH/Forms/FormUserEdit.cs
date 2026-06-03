using System;
using System.Windows.Forms;
using NHibernate;
using InformationSystemsNH.Entities;

namespace InformationSystemsNH.Forms
{
    public partial class FormUserEdit : Form
    {
        private ISession _session;
        private int _userId;
        private User _user;

        public FormUserEdit(ISession session, int userId = 0)
        {
            InitializeComponent();
            _session = session;
            _userId = userId;

            if (_userId > 0)
                LoadUser();
            else
                CreateNewUser();
        }

        private void LoadUser()
        {
            _user = _session.Get<User>(_userId);
            if (_user == null)
            {
                MessageBox.Show("Пользователь не найден");
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            txtUserName.Text = _user.name;           
            txtUserEmail.Text = _user.email;         
            txtUserPhone.Text = _user.phone;         
            dtpRegistration.Value = _user.registration_date;
        }

        private void CreateNewUser()
        {
            _user = new User
            {
                registration_date = DateTime.Now
            };
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                MessageBox.Show("Введите имя пользователя");
                return;
            }

            _user.name = txtUserName.Text;      
            _user.email = txtUserEmail.Text;
            _user.phone = txtUserPhone.Text;       
            _user.registration_date = dtpRegistration.Value; 

            _session.SaveOrUpdate(_user);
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