using System;
using System.Windows.Forms;

namespace ReminderApp
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            BuildMenu();
        }

        private void BuildMenu()
        {
            if (menuStrip1 != null)
            {
                Controls.Remove(menuStrip1);
                menuStrip1.Dispose();
            }

            var menu = new MenuStrip();

            var mRef = new ToolStripMenuItem("Справочники");

            var miTar = new ToolStripMenuItem("Тарифы");
            miTar.Click += (s, e) => new FormTariffs().ShowDialog();
            mRef.DropDownItems.Add(miTar);

            var miPrem = new ToolStripMenuItem("Помещения");
            miPrem.Click += (s, e) => new FormPremises().ShowDialog();

            var miOwn = new ToolStripMenuItem("Собственники");
            miOwn.Click += (s, e) => new FormOwners().ShowDialog();

            mRef.DropDownItems.Add(miPrem);
            mRef.DropDownItems.Add(miOwn);

            var mCh = new ToolStripMenuItem("Начисления");
            var miStatement = new ToolStripMenuItem("Ведомость");
            miStatement.Click += (s, e) => new FormStatement().ShowDialog();
            mCh.DropDownItems.Add(miStatement);
            var miCharge = new ToolStripMenuItem("Расчёт начислений");
            miCharge.Click += (s, e) => new FormCharge().ShowDialog();
            mCh.DropDownItems.Add(miCharge);


            var mRep = new ToolStripMenuItem("Отчёты");

            var mExit = new ToolStripMenuItem("Выход");
            mExit.Click += (s, e) => Close();

            menu.Items.AddRange(new ToolStripItem[] { mRef, mCh, mRep, mExit });

            MainMenuStrip = menu;
            Controls.Add(menu);
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
        }
    }
}