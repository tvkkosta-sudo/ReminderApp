using System;
using System.Windows.Forms;
using System.Data;

namespace ReminderApp
{
    public partial class FormStatement : Form
    {
        public FormStatement()
        {
            InitializeComponent();
            BuildUi();
        }

        private DateTimePicker dtPeriod;
        private TextBox txtHouse;
        private DataGridView grid;
        private Label lblTotal;

        private void BuildUi()
        {
            Text = "Ведомость начислений";
            Width = 950;
            Height = 520;
            StartPosition = FormStartPosition.CenterParent;

            dtPeriod = new DateTimePicker
            {
                Width = 110,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "MM.yyyy",
                ShowUpDown = true
            };

            txtHouse = new TextBox { Width = 100 };
            var btnShow = new Button { Text = "Показать", Width = 90 };
            var btnExport = new Button { Text = "Экспорт в Excel", Width = 120 };

            btnShow.Click += (s, e) => LoadData();
            btnExport.Click += (s, e) => ExportToExcel();

            var panel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40 };
            panel.Controls.AddRange(new Control[] {
                new Label { Text = "Период:", AutoSize = true, Padding = new Padding(0,8,0,0) },
                dtPeriod,
                new Label { Text = "Дом (адрес):", AutoSize = true, Padding = new Padding(0,8,0,0) },
                txtHouse,
                btnShow, btnExport
            });

            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            lblTotal = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 30,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Text = "Итого: 0,00 руб."
            };

            Controls.Add(grid);
            Controls.Add(panel);
            Controls.Add(lblTotal);
        }

        private void LoadData()
        {
            string period = dtPeriod.Value.ToString("yyyy-MM-01");
            string houseFilter = txtHouse.Text.Trim().Replace("'", "''");

            string sql = $@"
                SELECT h.street + ' ' + h.house_number AS Адрес,
                       p.number AS Номер,
                       t.service_name AS Услуга,
                       c.area AS [Площадь, кв. м],
                       c.rate AS Ставка,
                       c.amount AS Сумма
                FROM dbo.Charge c
                LEFT JOIN dbo.Premise p ON p.id_premise = c.id_premise
                LEFT JOIN dbo.House   h ON h.id_house   = p.id_house
                LEFT JOIN dbo.Tariff  t ON t.id_tariff  = c.id_tariff
                WHERE c.period = '{period}'";

            if (!string.IsNullOrEmpty(houseFilter))
                sql += $" AND (h.street LIKE N'%{houseFilter}%' OR h.house_number LIKE N'%{houseFilter}%')";

            sql += " ORDER BY h.street, h.house_number, p.number, t.service_name";

            var dt = Db.Query(sql);
            grid.DataSource = dt;

            decimal total = 0;
            foreach (DataRow row in dt.Rows)
                total += Convert.ToDecimal(row["Сумма"]);

            lblTotal.Text = $"Итого: {total:N2} руб.";
        }

        private void ExportToExcel()
        {
            if (grid.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "CSV-файл (*.csv)|*.csv",
                FileName = $"Ведомость_{dtPeriod.Value:MM.yyyy}.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            using (var sw = new System.IO.StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
            {
                // заголовки
                for (int i = 0; i < grid.Columns.Count; i++)
                {
                    if (i > 0) sw.Write(";");
                    sw.Write(grid.Columns[i].HeaderText);
                }
                sw.WriteLine();

                // строки
                foreach (DataGridViewRow row in grid.Rows)
                {
                    if (row.IsNewRow) continue;
                    for (int i = 0; i < grid.Columns.Count; i++)
                    {
                        if (i > 0) sw.Write(";");
                        sw.Write(Convert.ToString(row.Cells[i].Value)?.Replace(";", ","));
                    }
                    sw.WriteLine();
                }
            }

            MessageBox.Show("Ведомость экспортирована в CSV (открывается в Excel).");
        }
    }
}