using System;
using System.Windows.Forms;

namespace ReminderApp
{
    public partial class FormCharge : Form
    {
        public FormCharge()
        {
            InitializeComponent();
            BuildUi();
        }

        private DateTimePicker dtPeriod;
        private DataGridView grid;
        private Label lblTotal;

        private void BuildUi()
        {
            Text = "Расчёт начислений";
            Width = 900; Height = 500;
            StartPosition = FormStartPosition.CenterParent;

            dtPeriod = new DateTimePicker
            {
                Width = 110,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "MM.yyyy",
                ShowUpDown = true
            };

            var btnCalc = new Button { Text = "Рассчитать", Width = 100 };
            var btnSave = new Button { Text = "Сохранить", Width = 100 };
            btnCalc.Click += (s, e) => Calculate();
            btnSave.Click += (s, e) => SaveCharges();

            var panel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40 };
            panel.Controls.AddRange(new Control[] {
                new Label { Text = "Период:", AutoSize = true, Padding = new Padding(0,8,0,0) },
                dtPeriod, btnCalc, btnSave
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

        private void Calculate()
        {
            var dt = Db.Query(@"
                SELECT p.id_premise,
                       h.street + ' ' + h.house_number AS Адрес,
                       p.number AS Номер,
                       t.id_tariff,
                       t.service_name AS Услуга,
                       p.area AS Площадь,
                       t.rate_per_m2 AS Ставка,
                       ROUND(p.area * t.rate_per_m2, 2) AS Сумма
                FROM dbo.Premise p
                LEFT JOIN dbo.House h ON h.id_house = p.id_house
                CROSS JOIN dbo.Tariff t");

            grid.DataSource = dt;

            decimal total = 0;
            foreach (System.Data.DataRow row in dt.Rows)
                total += Convert.ToDecimal(row["Сумма"]);

            lblTotal.Text = $"Итого: {total:N2} руб.";
        }

        private void SaveCharges()
        {
            if (grid.Rows.Count == 0) { MessageBox.Show("Сначала выполните расчёт."); return; }

            string period = dtPeriod.Value.ToString("yyyy-MM-dd");
            int saved = 0;

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.Cells[0].Value == null) continue;

                var idPremise = row.Cells[0].Value;
                var idTariff = row.Cells[3].Value;
                var area = Convert.ToDecimal(row.Cells[5].Value);
                var rate = Convert.ToDecimal(row.Cells[6].Value);
                var amount = Convert.ToDecimal(row.Cells[7].Value);

                Db.Exec($@"INSERT INTO dbo.Charge (id_premise, id_tariff, period, area, rate, amount)
                           VALUES ({idPremise}, {idTariff}, '{period}',
                                   {area.ToString(System.Globalization.CultureInfo.InvariantCulture)},
                                   {rate.ToString(System.Globalization.CultureInfo.InvariantCulture)},
                                   {amount.ToString(System.Globalization.CultureInfo.InvariantCulture)})");
                saved++;
            }

            MessageBox.Show($"Сохранено начислений: {saved}");
        }
    }
}