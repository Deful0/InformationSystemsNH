using System;
using System.Windows.Forms;
using NHibernate;
using NHibernate.Cfg;
using InformationSystemsNH.Entities;

namespace InformationSystemsNH.Forms
{
    public partial class FormVipUsers : Form
    {
        private ISession _session;

        public FormVipUsers()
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
                var vipUsers = _session.QueryOver<VipUser>().List();
                vipUserBindingSource.DataSource = vipUsers;

                // При изменении выбранного VIP пользователя обновляем информацию
                vipUserBindingSource.CurrentChanged += (s, e) =>
                {
                    var currentVip = vipUserBindingSource.Current as VipUser;
                    if (currentVip != null && currentVip.user != null)
                    {
                        lblUserInfo.Text = $"Пользователь: {currentVip.user.name}, Почта: {currentVip.user.email}";
                    }
                    else if (currentVip != null)
                    {
                        lblUserInfo.Text = $"Пользователь: {currentVip.user_name}";
                    }
                    else
                    {
                        lblUserInfo.Text = "Выберите пользователя";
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
                    var vipUsers = _session.QueryOver<VipUser>().List();
                    vipUserBindingSource.DataSource = vipUsers;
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
            // Выбираем обычного пользователя и делаем его VIP
            var form = new FormUserSelect(_session);
            if (form.ShowDialog() == DialogResult.OK && form.SelectedUser != null)
            {
                try
                {
                    // Перезагружаем пользователя в текущей сессии
                    var user = _session.Get<User>(form.SelectedUser.id);

                    if (user == null)
                    {
                        MessageBox.Show("Пользователь не найден в базе данных");
                        return;
                    }

                    // Проверяем, не является ли уже VIP
                    var existingVip = _session.QueryOver<VipUser>()
                        .Where(v => v.user_id == user.id)
                        .SingleOrDefault();

                    if (existingVip != null)
                    {
                        MessageBox.Show($"Пользователь '{user.name}' уже является VIP!");
                        return;
                    }

                    // Создаём VIP пользователя
                    var vipUser = new VipUser
                    {
                        user = user,
                        user_id = user.id,
                        vip_card_number = GenerateCardNumber(),
                        discount_percent = 5
                    };

                    // Сохраняем VIP пользователя
                    _session.Save(vipUser);

                    // Обновляем связь у обычного пользователя
                    user.vip_user = vipUser;
                    _session.Update(user);

                    _session.Flush();

                    RefreshData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении VIP: {ex.Message}");
                    _session.Clear(); // Очищаем кэш сессии при ошибке
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var vip = vipUserBindingSource.Current as VipUser;
            if (vip == null)
            {
                MessageBox.Show("Выберите VIP пользователя");
                return;
            }

            var form = new FormVipEdit(_session, vip.user);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var vip = vipUserBindingSource.Current as VipUser;
            if (vip == null)
            {
                MessageBox.Show("Выберите VIP пользователя");
                return;
            }

            if (MessageBox.Show($"Удалить VIP статус пользователя '{vip.user_name}'?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    var user = vip.user;
                    user.vip_user = null;
                    _session.Delete(vip);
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
                vipUserBindingSource.EndEdit();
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

        private string GenerateCardNumber()
        {
            return "VIP" + DateTime.Now.Ticks.ToString().Substring(0, 8);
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