using System;
using System.Windows.Forms;

namespace ReminderApp
{
    public partial class FormOwners : Form
    {
        public FormOwners()
        {
            InitializeComponent();
            BuildUi();
            LoadData();
        }

        private DataGridView grid;
        private TextBox txtName, txtPhone;

        private void BuildUi()
        {
            Text = "Справочник собственников";
            Width = 700; Height = 450;
            StartPosition = FormStartPosition.CenterParent;

            txtName = new TextBox { Width = 250 };
            txtPhone = new TextBox { Width = 150 };
            var btnAdd = new Button { Text = "Добавить", Width = 90 };
            var btnDel = new Button { Text = "Удалить", Width = 90 };

            btnAdd.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text)) return;
                Db.Exec($@"INSERT INTO dbo.Owner (full_name, phone)
                           VALUES (N'{txtName.Text.Replace("'", "''")}', N'{txtPhone.Text.Replace("'", "''")}')");
                txtName.Text = txtPhone.Text = "";
                LoadData();
            };

            btnDel.Click += (s, e) =>
            {
                if (grid.CurrentRow != null)
                {
                    var id = grid.CurrentRow.Cells[0].Value;
                    Db.Exec($"DELETE FROM dbo.Owner WHERE id_owner = {id}");
                    LoadData();
                }
            };

            var panel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40 };
            panel.Controls.AddRange(new Control[] { txtName, txtPhone, btnAdd, btnDel });

            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            Controls.Add(grid);
            Controls.Add(panel);
        }

        private void LoadData()
        {
            grid.DataSource = Db.Query("SELECT id_owner AS Код, full_name AS ФИО, phone AS Телефон FROM dbo.Owner");
        }
    }
}