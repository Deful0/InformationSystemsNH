using InformationSystemsNH.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InformationSystemsNH
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            SetupMenu();
        }

        private void SetupMenu()
        {
            var menuStrip = new MenuStrip();

            // ========== СПРАВОЧНИКИ ==========
            var справочники = new ToolStripMenuItem("Справочники");

            var книги = new ToolStripMenuItem("Книги");
            книги.Click += (s, e) => { new FormBooks().ShowDialog(); };

            var авторы = new ToolStripMenuItem("Авторы");
            авторы.Click += (s, e) => { new FormAuthors().ShowDialog(); };

            var пользователи = new ToolStripMenuItem("Пользователи");
            пользователи.Click += (s, e) => { new FormUsers().ShowDialog(); };

            var vipUsers = new ToolStripMenuItem("VIP пользователи");
            vipUsers.Click += (s, e) => { new FormVipUsers().ShowDialog(); };

            var сотрудники = new ToolStripMenuItem("Сотрудники");
            сотрудники.Click += (s, e) => { new FormWorkers().ShowDialog(); };

            справочники.DropDownItems.Add(книги);
            справочники.DropDownItems.Add(авторы);
            справочники.DropDownItems.Add(пользователи);
            справочники.DropDownItems.Add(vipUsers);
            справочники.DropDownItems.Add(сотрудники);

            // ========== ДОКУМЕНТЫ ==========
            var документы = new ToolStripMenuItem("Документы");

            var аренда = new ToolStripMenuItem("Аренда книг");
            аренда.Click += (s, e) => { new FormRents().ShowDialog(); };

            документы.DropDownItems.Add(аренда);

            // ========== ДОБАВЛЯЕМ В МЕНЮ ==========
            menuStrip.Items.Add(справочники);
            menuStrip.Items.Add(документы);

            // Настройка формы
            this.MainMenuStrip = menuStrip;
            Controls.Add(menuStrip);
        }
    }
}
