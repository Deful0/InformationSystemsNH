using System;
using System.Windows.Forms;
using NHibernate;
using InformationSystemsNH.Entities;

namespace InformationSystemsNH.Forms
{
    public partial class FormVipEdit : Form
    {
        private ISession _session;
        private User _user;
        private VipUser _vipUser;

        public FormVipEdit(ISession session, User user)
        {
            InitializeComponent();
            _session = session;
            _user = user;

            if (_user.vip_user != null)
            {
                _vipUser = _user.vip_user;
                txtCardNumber.Text = _vipUser.vip_card_number;
                numDiscount.Value = _vipUser.discount_percent;
            }
            else
            {
                _vipUser = new VipUser { user = _user };
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCardNumber.Text))
            {
                MessageBox.Show("Введите номер VIP карты");
                return;
            }

            _vipUser.vip_card_number = txtCardNumber.Text;
            _vipUser.discount_percent = (int)numDiscount.Value;
            _vipUser.user = _user;
            _user.vip_user = _vipUser;

            _session.SaveOrUpdate(_vipUser);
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