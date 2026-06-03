using System;
using System.Windows.Forms;
using NHibernate;
using InformationSystemsNH.Entities;

namespace InformationSystemsNH.Forms
{
    public partial class FormWorkerEdit : Form
    {
        private ISession _session;
        private int _workerId;
        private Worker _worker;

        public FormWorkerEdit(ISession session, int workerId = 0)
        {
            InitializeComponent();
            _session = session;
            _workerId = workerId;

            if (_workerId > 0)
                LoadWorker();
            else
                CreateNewWorker();
        }

        private void LoadWorker()
        {
            _worker = _session.Get<Worker>(_workerId);
            if (_worker == null)
            {
                MessageBox.Show("Сотрудник не найден");
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            txtWorkerName.Text = _worker.name;
            txtWorkerEmail.Text = _worker.email;
            txtWorkerPhone.Text = _worker.phone;
            dtpRegistration.Value = _worker.registration_date != DateTime.MinValue
                ? _worker.registration_date
                : DateTime.Now;
            txtWorkerPosition.Text = _worker.position;
        }

        private void CreateNewWorker()
        {
            _worker = new Worker
            {
                registration_date = DateTime.Now
            };
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtWorkerName.Text))
            {
                MessageBox.Show("Введите имя сотрудника");
                return;
            }

            _worker.name = txtWorkerName.Text;
            _worker.email = txtWorkerEmail.Text;
            _worker.phone = txtWorkerPhone.Text;
            _worker.registration_date = dtpRegistration.Value;
            _worker.position = txtWorkerPosition.Text;

            _session.SaveOrUpdate(_worker);
            _session.Flush();

            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}