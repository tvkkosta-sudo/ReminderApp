using System;
using System.Windows.Forms;

namespace ReminderApp
{
    public partial class FormTariffs : Form
    {
        public FormTariffs()
        {
            InitializeComponent();
            BuildUi();
            LoadData();
        }

        private DataGridView grid;
        private ComboBox cmbService;
        private TextBox txtRate;

        private void BuildUi()
        {
            Text = "Справочник тарифов";
            Width = 800;
            Height = 450;
            StartPosition = FormStartPosition.CenterParent;

            cmbService = new ComboBox { Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbService.Items.Add("Содержание жилого помещения");
            cmbService.Items.Add("Текущий ремонт");
            cmbService.SelectedIndex = 0;

            txtRate = new TextBox { Width = 80 };
            var btnAdd = new Button { Text = "Добавить", Width = 90 };
            var btnDel = new Button { Text = "Удалить", Width = 90 };

            btnAdd.Click += (s, e) =>
            {
                if (!decimal.TryParse(txtRate.Text, out var rate))
                {
                    MessageBox.Show("Введите ставку числом, например 24.50");
                    return;
                }

                string service = cmbService.Text.Replace("'", "''");
                var existing = Db.Query($"SELECT id_tariff FROM dbo.Tariff WHERE service_name = N'{service}'");

                if (existing.Rows.Count > 0)
                {
                    // услуга уже есть — обновляем ставку
                    var id = existing.Rows[0]["id_tariff"];
                    Db.Exec($@"UPDATE dbo.Tariff
                               SET rate_per_m2 = {rate.ToString(System.Globalization.CultureInfo.InvariantCulture)}
                               WHERE id_tariff = {id}");
                    MessageBox.Show("Услуга уже есть — ставка обновлена.");
                }
                else
                {
                    Db.Exec($@"INSERT INTO dbo.Tariff (service_name, rate_per_m2)
                               VALUES (N'{service}', {rate.ToString(System.Globalization.CultureInfo.InvariantCulture)})");
                }

                txtRate.Text = "";
                LoadData();
            };

            btnDel.Click += (s, e) =>
            {
                if (grid.CurrentRow != null)
                {
                    var id = grid.CurrentRow.Cells[0].Value;
                    Db.Exec($"DELETE FROM dbo.Tariff WHERE id_tariff = {id}");
                    LoadData();
                }
            };

            var panel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40 };
            panel.Controls.AddRange(new Control[] {
                new Label { Text = "Услуга:", AutoSize = true, Padding = new Padding(0,8,0,0) }, cmbService,
                new Label { Text = "Ставка:", AutoSize = true, Padding = new Padding(0,8,0,0) }, txtRate,
                btnAdd, btnDel
            });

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
            grid.DataSource = Db.Query(
                "SELECT id_tariff AS Код, service_name AS Услуга, rate_per_m2 AS [Ставка, руб./кв. м] FROM dbo.Tariff");
        }
    }
}