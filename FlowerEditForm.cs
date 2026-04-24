using System;
using System.Windows.Forms;

namespace FlowerShop
{
    public partial class FlowerEditForm : Form
    {
        private Flower flower;
        private TextBox txtName;
        private TextBox txtColor;
        private NumericUpDown numPrice;
        private ComboBox cmbSeason;
        private Button btnOK;
        private Button btnCancel;

        public Flower Flower => flower;

        public FlowerEditForm(Flower existingFlower = null)
        {
            InitializeComponent();

            if (existingFlower != null)
            {
                flower = existingFlower;
                LoadFlowerData();
                this.Text = "Редактирование цветка";
            }
            else
            {
                flower = new Flower();
                this.Text = "Добавление цветка";
            }
        }

        private void InitializeComponent()
        {
            this.Text = "Цветок";
            this.Size = new System.Drawing.Size(400, 250);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 2;
            layout.RowCount = 5;
            layout.Padding = new Padding(10);

            layout.Controls.Add(new Label() { Text = "Название:", TextAlign = System.Drawing.ContentAlignment.MiddleRight }, 0, 0);
            txtName = new TextBox() { Dock = DockStyle.Fill };
            layout.Controls.Add(txtName, 1, 0);

            layout.Controls.Add(new Label() { Text = "Цвет:", TextAlign = System.Drawing.ContentAlignment.MiddleRight }, 0, 1);
            txtColor = new TextBox() { Dock = DockStyle.Fill };
            layout.Controls.Add(txtColor, 1, 1);

            layout.Controls.Add(new Label() { Text = "Цена (руб):", TextAlign = System.Drawing.ContentAlignment.MiddleRight }, 0, 2);
            numPrice = new NumericUpDown() { DecimalPlaces = 2, Minimum = 0, Maximum = 10000, Dock = DockStyle.Fill };
            layout.Controls.Add(numPrice, 1, 2);

            layout.Controls.Add(new Label() { Text = "Сезон:", TextAlign = System.Drawing.ContentAlignment.MiddleRight }, 0, 3);
            cmbSeason = new ComboBox() { Dock = DockStyle.Fill };
            cmbSeason.Items.AddRange(new string[] { "Всесезонный", "Весна", "Лето", "Осень", "Зима" });
            layout.Controls.Add(cmbSeason, 1, 3);

            FlowLayoutPanel buttonPanel = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            btnOK = new Button() { Text = "OK", DialogResult = DialogResult.OK, Width = 80 };
            btnCancel = new Button() { Text = "Отмена", DialogResult = DialogResult.Cancel, Width = 80 };
            buttonPanel.Controls.Add(btnCancel);
            buttonPanel.Controls.Add(btnOK);
            layout.Controls.Add(buttonPanel, 1, 4);

            layout.SetColumnSpan(buttonPanel, 2);

            this.Controls.Add(layout);

            btnOK.Click += BtnOK_Click;
        }

        private void LoadFlowerData()
        {
            txtName.Text = flower.Name;
            txtColor.Text = flower.Color;
            numPrice.Value = (decimal)flower.Price;
            cmbSeason.Text = flower.Season;
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название цветка", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtColor.Text))
            {
                MessageBox.Show("Введите цвет цветка", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }

            flower.Name = txtName.Text;
            flower.Color = txtColor.Text;
            flower.Price = (double)numPrice.Value;
            flower.Season = cmbSeason.Text;
        }
    }
}