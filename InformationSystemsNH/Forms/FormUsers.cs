using System;
using System.Windows.Forms;
using NHibernate;
using NHibernate.Cfg;
using InformationSystemsNH.Entities;

namespace InformationSystemsNH.Forms
{
    public partial class FormUsers : Form
    {
        private ISession _session;
        private bool _isDisposing = false;

        public FormUsers()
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
                if (_session == null || !_session.IsOpen)
                {
                    // Если сессия закрыта, пересоздаём
                    var c = new Configuration();
                    c.Configure();
                    c.AddAssembly("InformationSystemsNH");
                    _session = c.BuildSessionFactory().OpenSession();
                }

                var users = _session.QueryOver<User>().List();
                userBindingSource.DataSource = users;

                // При изменении выбранного пользователя обновляем список аренды
                userBindingSource.CurrentChanged += (s, e) =>
                {
                    var currentUser = userBindingSource.Current as User;
                    if (currentUser != null)
                    {
                        rentBindingSource.DataSource = currentUser.rents;

                        if (currentUser.vip_user != null)
                        {
                            lblVipStatus.Text = $"VIP статус: Карта №{currentUser.vip_user.vip_card_number}, Скидка {currentUser.vip_user.discount_percent}%";
                            btnMakeVip.Enabled = false;
                            btnRemoveVip.Enabled = true;
                        }
                        else
                        {
                            lblVipStatus.Text = "VIP статус: нет";
                            btnMakeVip.Enabled = true;
                            btnRemoveVip.Enabled = false;
                        }
                    }
                };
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
                    var users = _session.QueryOver<User>().List();
                    userBindingSource.DataSource = users;

                    var currentUser = userBindingSource.Current as User;
                    if (currentUser != null)
                    {
                        rentBindingSource.DataSource = currentUser.rents;
                    }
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
            var form = new FormUserEdit(_session);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var user = userBindingSource.Current as User;
            if (user == null)
            {
                MessageBox.Show("Выберите пользователя");
                return;
            }

            var form = new FormUserEdit(_session, user.id);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var user = userBindingSource.Current as User;
            if (user == null)
            {
                MessageBox.Show("Выберите пользователя");
                return;
            }

            if (user.rents != null && user.rents.Count > 0)
            {
                MessageBox.Show($"Нельзя удалить пользователя '{user.name}', так как у него есть аренда книг.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить пользователя '{user.name}'?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    if (user.vip_user != null)
                    {
                        _session.Delete(user.vip_user);
                    }
                    _session.Delete(user);
                    _session.Flush();
                    RefreshData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}");
                }
            }
        }

        private void btnMakeVip_Click(object sender, EventArgs e)
        {
            var user = userBindingSource.Current as User;
            if (user == null)
            {
                MessageBox.Show("Выберите пользователя");
                return;
            }

            var form = new FormVipEdit(_session, user);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshData();
            }
        }

        private void btnRemoveVip_Click(object sender, EventArgs e)
        {
            var user = userBindingSource.Current as User;
            if (user == null)
            {
                MessageBox.Show("Выберите пользователя");
                return;
            }

            if (MessageBox.Show($"Удалить VIP статус у пользователя '{user.name}'?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    _session.Delete(user.vip_user);
                    user.vip_user = null;
                    _session.SaveOrUpdate(user);
                    _session.Flush();
                    RefreshData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            try
            {
                userBindingSource.EndEdit();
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