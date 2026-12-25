using System;
using System.Windows.Forms;

namespace ReminderApp
{
    public partial class FormPremises : Form
    {
        public FormPremises()
        {
            InitializeComponent();
            BuildUi();
            LoadData();
        }

        private DataGridView grid;
        private TextBox txtHouse, txtOwner, txtNumber, txtArea;

        private void BuildUi()
        {
            Text = "Справочник помещений";
            Width = 850;
            Height = 450;
            StartPosition = FormStartPosition.CenterParent;

            txtHouse = new TextBox { Width = 60 };
            txtOwner = new TextBox { Width = 60 };
            txtNumber = new TextBox { Width = 60 };
            txtArea = new TextBox { Width = 70 };

            var btnAdd = new Button { Text = "Добавить", Width = 90 };
            var btnDel = new Button { Text = "Удалить", Width = 90 };

            btnAdd.Click += (s, e) =>
            {
                if (!int.TryParse(txtHouse.Text, out var house) ||
                    !int.TryParse(txtOwner.Text, out var owner) ||
                    !int.TryParse(txtNumber.Text, out var number) ||
                    !decimal.TryParse(txtArea.Text, out var area))
                {
                    MessageBox.Show("Проверьте: Дом, Собственник, Номер — целые числа; Площадь — дробь через точку.");
                    return;
                }

                Db.Exec($@"INSERT INTO dbo.Premise (id_house, id_owner, number, area)
                           VALUES ({house}, {owner}, {number}, {area.ToString(System.Globalization.CultureInfo.InvariantCulture)})");

                txtHouse.Text = txtOwner.Text = txtNumber.Text = txtArea.Text = "";
                LoadData();
            };

            btnDel.Click += (s, e) =>
            {
                if (grid.CurrentRow != null)
                {
                    var id = grid.CurrentRow.Cells[0].Value;
                    Db.Exec($"DELETE FROM dbo.Premise WHERE id_premise = {id}");
                    LoadData();
                }
            };

            var panel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40 };
            panel.Controls.AddRange(new Control[] {
                new Label { Text = "Дом:", AutoSize = true, Padding = new Padding(0,8,0,0) }, txtHouse,
                new Label { Text = "Собственник:", AutoSize = true, Padding = new Padding(0,8,0,0) }, txtOwner,
                new Label { Text = "Номер:", AutoSize = true, Padding = new Padding(0,8,0,0) }, txtNumber,
                new Label { Text = "Площадь:", AutoSize = true, Padding = new Padding(0,8,0,0) }, txtArea,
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
            grid.DataSource = Db.Query(@"
                SELECT p.id_premise AS Код,
                       h.street + ' ' + h.house_number AS Адрес,
                       p.id_owner AS [Собственник],
                       p.number AS Номер,
                       p.area AS [Площадь, кв. м]
                FROM dbo.Premise p
                LEFT JOIN dbo.House h ON h.id_house = p.id_house");
        }
    }
}