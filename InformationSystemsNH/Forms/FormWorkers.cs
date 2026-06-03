using System;
using System.Windows.Forms;
using NHibernate;
using NHibernate.Cfg;
using InformationSystemsNH.Entities;

namespace InformationSystemsNH.Forms
{
    public partial class FormWorkers : Form
    {
        private ISession _session;

        public FormWorkers()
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
                var workers = _session.QueryOver<Worker>().List();
                workerBindingSource.DataSource = workers;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void RefreshData()
        {
            try
            {
                if (_session != null && _session.IsOpen)
                {
                    var workers = _session.QueryOver<Worker>().List();
                    workerBindingSource.DataSource = workers;
                }
                else
                {
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new FormWorkerEdit(_session);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var worker = workerBindingSource.Current as Worker;
            if (worker == null)
            {
                MessageBox.Show("Выберите сотрудника");
                return;
            }

            var form = new FormWorkerEdit(_session, worker.id);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var worker = workerBindingSource.Current as Worker;
            if (worker == null)
            {
                MessageBox.Show("Выберите сотрудника");
                return;
            }

            if (MessageBox.Show($"Удалить сотрудника '{worker.name}'?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    _session.Delete(worker);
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
                workerBindingSource.EndEdit();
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