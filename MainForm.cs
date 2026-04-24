using System;
using System.Windows.Forms;

namespace FlowerShop
{
    public partial class MainForm : Form
    {
        private DatabaseHelper dbHelper;
        private DataGridView flowersGridView;
        private DataGridView bouquetsGridView;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Цветочный магазин";
            this.Size = new System.Drawing.Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            TabControl tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;

            //цветы
            TabPage flowersTab = new TabPage("Цветы");

            Panel flowersPanel = new Panel();
            flowersPanel.Height = 80;
            flowersPanel.Dock = DockStyle.Top;

            Button addFlowerBtn = new Button() { Text = "Добавить", Location = new System.Drawing.Point(10, 10), Width = 100, Height = 30 };
            Button editFlowerBtn = new Button() { Text = "Редактировать", Location = new System.Drawing.Point(120, 10), Width = 100, Height = 30 };
            Button deleteFlowerBtn = new Button() { Text = "Удалить", Location = new System.Drawing.Point(230, 10), Width = 100, Height = 30 };
            Button refreshFlowersBtn = new Button() { Text = "Обновить", Location = new System.Drawing.Point(340, 10), Width = 100, Height = 30 };
            Button buyFlowerBtn = new Button() { Text = "Купить", Location = new System.Drawing.Point(450, 10), Width = 100, Height = 30 };
            Button waterFlowerBtn = new Button() { Text = "Полить", Location = new System.Drawing.Point(10, 45), Width = 100, Height = 30 };
            Button fertilizeFlowerBtn = new Button() { Text = "Удобрить", Location = new System.Drawing.Point(120, 45), Width = 100, Height = 30 };
            Button infoFlowerBtn = new Button() { Text = "Информация", Location = new System.Drawing.Point(230, 45), Width = 100, Height = 30 };

            refreshFlowersBtn.Click += (s, e) => LoadFlowers();
            buyFlowerBtn.Click += BuyFlower_Click;
            infoFlowerBtn.Click += InfoFlower_Click;

            flowersPanel.Controls.Add(addFlowerBtn);
            flowersPanel.Controls.Add(editFlowerBtn);
            flowersPanel.Controls.Add(deleteFlowerBtn);
            flowersPanel.Controls.Add(refreshFlowersBtn);
            flowersPanel.Controls.Add(buyFlowerBtn);
            flowersPanel.Controls.Add(waterFlowerBtn);
            flowersPanel.Controls.Add(fertilizeFlowerBtn);
            flowersPanel.Controls.Add(infoFlowerBtn);

            flowersGridView = new DataGridView();
            flowersGridView.Dock = DockStyle.Fill;
            flowersGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            flowersGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            flowersGridView.MultiSelect = false;
            flowersGridView.ReadOnly = true;
            flowersGridView.AllowUserToAddRows = false;
            flowersGridView.AllowUserToDeleteRows = false;
            flowersGridView.RowHeadersVisible = false;

            flowersTab.Controls.Add(flowersGridView);
            flowersTab.Controls.Add(flowersPanel);

           //букеты
            TabPage bouquetsTab = new TabPage("Букеты");

            Panel bouquetsPanel = new Panel();
            bouquetsPanel.Height = 80;
            bouquetsPanel.Dock = DockStyle.Top;

            Button addBouquetBtn = new Button() { Text = "Добавить", Location = new System.Drawing.Point(10, 10), Width = 100, Height = 30 };
            Button editBouquetBtn = new Button() { Text = "Редактировать", Location = new System.Drawing.Point(120, 10), Width = 100, Height = 30 };
            Button deleteBouquetBtn = new Button() { Text = "Удалить", Location = new System.Drawing.Point(230, 10), Width = 100, Height = 30 };
            Button refreshBouquetsBtn = new Button() { Text = "Обновить", Location = new System.Drawing.Point(340, 10), Width = 100, Height = 30 };
            Button buyBouquetBtn = new Button() { Text = "Купить", Location = new System.Drawing.Point(450, 10), Width = 100, Height = 30 };

            Button addFlowerToBouquetBtn = new Button() { Text = "Добавить цветок", Location = new System.Drawing.Point(10, 45), Width = 120, Height = 30 };
            Button removeFlowerFromBouquetBtn = new Button() { Text = "Убрать цветок", Location = new System.Drawing.Point(140, 45), Width = 120, Height = 30 };
            Button changeWrappingBtn = new Button() { Text = "Сменить упаковку", Location = new System.Drawing.Point(270, 45), Width = 130, Height = 30 };
            Button infoBouquetBtn = new Button() { Text = "Информация", Location = new System.Drawing.Point(410, 45), Width = 100, Height = 30 };

            refreshBouquetsBtn.Click += (s, e) => LoadBouquets();
            buyBouquetBtn.Click += BuyBouquet_Click;
            infoBouquetBtn.Click += InfoBouquet_Click;

            bouquetsPanel.Controls.Add(addBouquetBtn);
            bouquetsPanel.Controls.Add(editBouquetBtn);
            bouquetsPanel.Controls.Add(deleteBouquetBtn);
            bouquetsPanel.Controls.Add(refreshBouquetsBtn);
            bouquetsPanel.Controls.Add(buyBouquetBtn);
            bouquetsPanel.Controls.Add(addFlowerToBouquetBtn);
            bouquetsPanel.Controls.Add(removeFlowerFromBouquetBtn);
            bouquetsPanel.Controls.Add(changeWrappingBtn);
            bouquetsPanel.Controls.Add(infoBouquetBtn);

            bouquetsGridView = new DataGridView();
            bouquetsGridView.Dock = DockStyle.Fill;
            bouquetsGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            bouquetsGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            bouquetsGridView.MultiSelect = false;
            bouquetsGridView.ReadOnly = true;
            bouquetsGridView.AllowUserToAddRows = false;
            bouquetsGridView.AllowUserToDeleteRows = false;
            bouquetsGridView.RowHeadersVisible = false;

            bouquetsTab.Controls.Add(bouquetsGridView);
            bouquetsTab.Controls.Add(bouquetsPanel);

            tabControl.TabPages.Add(flowersTab);
            tabControl.TabPages.Add(bouquetsTab);
            this.Controls.Add(tabControl);

            addFlowerBtn.Click += AddFlower_Click;
            editFlowerBtn.Click += EditFlower_Click;
            deleteFlowerBtn.Click += DeleteFlower_Click;
            waterFlowerBtn.Click += WaterFlower_Click;
            fertilizeFlowerBtn.Click += FertilizeFlower_Click;

            addBouquetBtn.Click += AddBouquet_Click;
            editBouquetBtn.Click += EditBouquet_Click;
            deleteBouquetBtn.Click += DeleteBouquet_Click;
            addFlowerToBouquetBtn.Click += AddFlowerToBouquet_Click;
            removeFlowerFromBouquetBtn.Click += RemoveFlowerFromBouquet_Click;
            changeWrappingBtn.Click += ChangeWrapping_Click;

            this.Load += MainForm_Load;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            try
            {
                string host = "localhost";
                string database = "flower_shop";
                string username = "postgres";
                string password = "12345678";

                dbHelper = new DatabaseHelper(host, database, username, password);
                dbHelper.CreateTables();

                LoadFlowers();
                LoadBouquets();

                MessageBox.Show("Подключение к БД успешно!", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dbHelper = null;
            }
        }
        //загрузка цветов
        private void LoadFlowers()
        {
            try
            {
                if (dbHelper == null)
                {
                    MessageBox.Show("База данных не подключена!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var flowers = dbHelper.GetAllFlowers();

                flowersGridView.DataSource = null;
                flowersGridView.Rows.Clear();
                flowersGridView.Columns.Clear();

                System.Data.DataTable table = new System.Data.DataTable();
                table.Columns.Add("ID", typeof(int));
                table.Columns.Add("Название", typeof(string));
                table.Columns.Add("Цвет", typeof(string));
                table.Columns.Add("Цена", typeof(decimal));
                table.Columns.Add("Сезон", typeof(string));

                foreach (var flower in flowers)
                {
                    table.Rows.Add(flower.Id, flower.Name, flower.Color, flower.Price, flower.Season);
                }

                flowersGridView.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки цветов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //загрузка букетов
        private void LoadBouquets()
        {
            try
            {
                if (dbHelper == null)
                {
                    MessageBox.Show("База данных не подключена!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var bouquets = dbHelper.GetAllBouquets();

                bouquetsGridView.DataSource = null;
                bouquetsGridView.Rows.Clear();
                bouquetsGridView.Columns.Clear();

                System.Data.DataTable table = new System.Data.DataTable();
                table.Columns.Add("ID", typeof(int));
                table.Columns.Add("Название", typeof(string));
                table.Columns.Add("Упаковка", typeof(string));
                table.Columns.Add("Цена", typeof(decimal));
                table.Columns.Add("Кол-во цветов", typeof(int));

                foreach (var bouquet in bouquets)
                {
                    table.Rows.Add(bouquet.Id, bouquet.Name, bouquet.WrappingType, bouquet.Price, bouquet.FlowerCount);
                }

                bouquetsGridView.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки букетов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //вирутальный метод информация
        private void InfoFlower_Click(object sender, EventArgs e)
        {
            if (flowersGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите цветок", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedId = Convert.ToInt32(flowersGridView.SelectedRows[0].Cells["ID"].Value);
            var flowers = dbHelper.GetAllFlowers();
            Flower flower = flowers.Find(f => f.Id == selectedId);

            MessageBox.Show(flower.DisplayInfo(), "Информация о цветке",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void InfoBouquet_Click(object sender, EventArgs e)
        {
            if (bouquetsGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите букет", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedId = Convert.ToInt32(bouquetsGridView.SelectedRows[0].Cells["ID"].Value);
            var bouquets = dbHelper.GetAllBouquets();
            Bouquet bouquet = bouquets.Find(b => b.Id == selectedId);

            MessageBox.Show(bouquet.DisplayInfo(), "Информация о букете",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        //вирутальный метод покупка
        private void BuyFlower_Click(object sender, EventArgs e)
        {
            if (flowersGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите цветок", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedId = Convert.ToInt32(flowersGridView.SelectedRows[0].Cells["ID"].Value);
            var flowers = dbHelper.GetAllFlowers();
            Flower flower = flowers.Find(f => f.Id == selectedId);

            string result = flower.Buy();

            if (result.Contains("куплен"))
            {
                dbHelper.DeleteFlower(selectedId);
                LoadFlowers();
            }

            MessageBox.Show(result, "Покупка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BuyBouquet_Click(object sender, EventArgs e)
        {
            if (bouquetsGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите букет", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedId = Convert.ToInt32(bouquetsGridView.SelectedRows[0].Cells["ID"].Value);
            var bouquets = dbHelper.GetAllBouquets();
            Bouquet bouquet = bouquets.Find(b => b.Id == selectedId);

            string result = bouquet.Buy();

            if (result.Contains("куплен"))
            {
                dbHelper.DeleteBouquet(selectedId);
                LoadBouquets();
            }

            MessageBox.Show(result, "Покупка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

       //добавление 
        private void AddFlower_Click(object sender, EventArgs e)
        {
            if (dbHelper == null)
            {
                MessageBox.Show("База данных не подключена!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FlowerEditForm editForm = new FlowerEditForm();
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    dbHelper.AddFlower(editForm.Flower);
                    LoadFlowers();
                    MessageBox.Show("Цветок успешно добавлен!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        //редактировние записи
        private void EditFlower_Click(object sender, EventArgs e)
        {
            if (dbHelper == null)
            {
                MessageBox.Show("База данных не подключена!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (flowersGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите цветок для редактирования", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedId = Convert.ToInt32(flowersGridView.SelectedRows[0].Cells["ID"].Value);
            var flowers = dbHelper.GetAllFlowers();
            Flower flower = flowers.Find(f => f.Id == selectedId);

            FlowerEditForm editForm = new FlowerEditForm(flower);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    dbHelper.UpdateFlower(editForm.Flower);
                    LoadFlowers();
                    MessageBox.Show("Цветок успешно обновлен!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //удаление
        private void DeleteFlower_Click(object sender, EventArgs e)
        {
            if (dbHelper == null)
            {
                MessageBox.Show("База данных не подключена!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (flowersGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите цветок для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedId = Convert.ToInt32(flowersGridView.SelectedRows[0].Cells["ID"].Value);
            string selectedName = flowersGridView.SelectedRows[0].Cells["Название"].Value.ToString();

            DialogResult result = MessageBox.Show($"Удалить цветок \"{selectedName}\"?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    dbHelper.DeleteFlower(selectedId);
                    LoadFlowers();
                    MessageBox.Show("Цветок удален!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //полив
        private void WaterFlower_Click(object sender, EventArgs e)
        {
            if (flowersGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите цветок", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedId = Convert.ToInt32(flowersGridView.SelectedRows[0].Cells["ID"].Value);
            var flowers = dbHelper.GetAllFlowers();
            Flower flower = flowers.Find(f => f.Id == selectedId);

            string result = flower.Water();
            MessageBox.Show(result, "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //удобрение
        private void FertilizeFlower_Click(object sender, EventArgs e)
        {
            if (flowersGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите цветок", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedId = Convert.ToInt32(flowersGridView.SelectedRows[0].Cells["ID"].Value);
            var flowers = dbHelper.GetAllFlowers();
            Flower flower = flowers.Find(f => f.Id == selectedId);

            string result = flower.Fertilize();
            MessageBox.Show(result, "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //добавление букета
        private void AddBouquet_Click(object sender, EventArgs e)
        {
            if (dbHelper == null)
            {
                MessageBox.Show("База данных не подключена!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            BouquetEditForm editForm = new BouquetEditForm();
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    dbHelper.AddBouquet(editForm.Bouquet);
                    LoadBouquets();
                    MessageBox.Show("Букет успешно добавлен!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //редактировнаие букета
        private void EditBouquet_Click(object sender, EventArgs e)
        {
            if (dbHelper == null)
            {
                MessageBox.Show("База данных не подключена!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (bouquetsGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите букет для редактирования", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedId = Convert.ToInt32(bouquetsGridView.SelectedRows[0].Cells["ID"].Value);
            var bouquets = dbHelper.GetAllBouquets();
            Bouquet bouquet = bouquets.Find(b => b.Id == selectedId);

            BouquetEditForm editForm = new BouquetEditForm(bouquet);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    dbHelper.UpdateBouquet(editForm.Bouquet);
                    LoadBouquets();
                    MessageBox.Show("Букет успешно обновлен!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //удаление букета
        private void DeleteBouquet_Click(object sender, EventArgs e)
        {
            if (dbHelper == null)
            {
                MessageBox.Show("База данных не подключена!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (bouquetsGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите букет для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedId = Convert.ToInt32(bouquetsGridView.SelectedRows[0].Cells["ID"].Value);
            string selectedName = bouquetsGridView.SelectedRows[0].Cells["Название"].Value.ToString();

            DialogResult result = MessageBox.Show($"Удалить букет \"{selectedName}\"?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    dbHelper.DeleteBouquet(selectedId);
                    LoadBouquets();
                    MessageBox.Show("Букет удален!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //добавить цветок в букет
        private void AddFlowerToBouquet_Click(object sender, EventArgs e)
        {
            if (dbHelper == null)
            {
                MessageBox.Show("База данных не подключена!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (bouquetsGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите букет", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedId = Convert.ToInt32(bouquetsGridView.SelectedRows[0].Cells["ID"].Value);
            var bouquets = dbHelper.GetAllBouquets();
            Bouquet bouquet = bouquets.Find(b => b.Id == selectedId);

            string result = bouquet.AddFlower();
            dbHelper.UpdateBouquet(bouquet);
            LoadBouquets();
            MessageBox.Show(result, "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //убрать цветок из букета
        private void RemoveFlowerFromBouquet_Click(object sender, EventArgs e)
        {
            if (dbHelper == null)
            {
                MessageBox.Show("База данных не подключена!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (bouquetsGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите букет", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedId = Convert.ToInt32(bouquetsGridView.SelectedRows[0].Cells["ID"].Value);
            var bouquets = dbHelper.GetAllBouquets();
            Bouquet bouquet = bouquets.Find(b => b.Id == selectedId);

            string result = bouquet.RemoveFlower();
            dbHelper.UpdateBouquet(bouquet);
            LoadBouquets();
            MessageBox.Show(result, "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //изменить упаковку
        private void ChangeWrapping_Click(object sender, EventArgs e)
        {
            if (dbHelper == null)
            {
                MessageBox.Show("База данных не подключена!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (bouquetsGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите букет", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedId = Convert.ToInt32(bouquetsGridView.SelectedRows[0].Cells["ID"].Value);
            var bouquets = dbHelper.GetAllBouquets();
            Bouquet bouquet = bouquets.Find(b => b.Id == selectedId);

            string newWrapping = ShowInputDialog("Смена упаковки", "Введите новый тип упаковки:", bouquet.WrappingType);

            if (!string.IsNullOrWhiteSpace(newWrapping))
            {
                string result = bouquet.ChangeWrapping(newWrapping);
                dbHelper.UpdateBouquet(bouquet);
                LoadBouquets();
                MessageBox.Show(result, "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private string ShowInputDialog(string title, string promptText, string defaultValue = "")
        {
            Form dialog = new Form();
            dialog.Text = title;
            dialog.Size = new System.Drawing.Size(400, 160);
            dialog.StartPosition = FormStartPosition.CenterParent;
            dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
            dialog.MaximizeBox = false;
            dialog.MinimizeBox = false;

            Label label = new Label();
            label.Text = promptText;
            label.Location = new System.Drawing.Point(12, 20);
            label.Size = new System.Drawing.Size(360, 20);

            TextBox textBox = new TextBox();
            textBox.Text = defaultValue;
            textBox.Location = new System.Drawing.Point(12, 45);
            textBox.Size = new System.Drawing.Size(360, 23);

            Button okButton = new Button();
            okButton.Text = "OK";
            okButton.DialogResult = DialogResult.OK;
            okButton.Location = new System.Drawing.Point(212, 80);
            okButton.Size = new System.Drawing.Size(75, 30);

            Button cancelButton = new Button();
            cancelButton.Text = "Отмена";
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.Location = new System.Drawing.Point(297, 80);
            cancelButton.Size = new System.Drawing.Size(75, 30);

            dialog.Controls.Add(label);
            dialog.Controls.Add(textBox);
            dialog.Controls.Add(okButton);
            dialog.Controls.Add(cancelButton);

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                return textBox.Text;
            }
            return "";
        }
    }
}