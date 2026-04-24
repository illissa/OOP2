using System;
using System.Windows.Forms;

namespace FlowerShop
{
    public partial class BouquetEditForm : Form
    {
        private Bouquet bouquet;
        private TextBox txtName;
        private TextBox txtWrapping;
        private NumericUpDown numPrice;
        private NumericUpDown numFlowerCount;
        private Button btnOK;
        private TableLayoutPanel layout;
        private Label lblName;
        private Label lblWrapping;
        private Label lblPrice;
        private Label lblFlowerCount;
        private FlowLayoutPanel buttonPanel;
        private Button btnCancel;

        public Bouquet Bouquet => bouquet;

        public BouquetEditForm(Bouquet existingBouquet = null)
        {
            InitializeComponent();

            if (existingBouquet != null)
            {
                bouquet = existingBouquet;
                LoadBouquetData();
                this.Text = "Редактирование букета";
            }
            else
            {
                bouquet = new Bouquet();
                bouquet.Name = "";
                bouquet.WrappingType = "";
                bouquet.Price = 0;
                bouquet.FlowerCount = 1;
                this.Text = "Добавление букета";
            }
        }

        private void InitializeComponent()
        {
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblWrapping = new System.Windows.Forms.Label();
            this.txtWrapping = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.numPrice = new System.Windows.Forms.NumericUpDown();
            this.lblFlowerCount = new System.Windows.Forms.Label();
            this.numFlowerCount = new System.Windows.Forms.NumericUpDown();
            this.buttonPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.layout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowerCount)).BeginInit();
            this.buttonPanel.SuspendLayout();
            this.SuspendLayout();

            // layout
            this.layout.ColumnCount = 2;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.layout.Controls.Add(this.lblName, 0, 0);
            this.layout.Controls.Add(this.txtName, 1, 0);
            this.layout.Controls.Add(this.lblWrapping, 0, 1);
            this.layout.Controls.Add(this.txtWrapping, 1, 1);
            this.layout.Controls.Add(this.lblPrice, 0, 2);
            this.layout.Controls.Add(this.numPrice, 1, 2);
            this.layout.Controls.Add(this.lblFlowerCount, 0, 3);
            this.layout.Controls.Add(this.numFlowerCount, 1, 3);
            this.layout.Controls.Add(this.buttonPanel, 1, 4);
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Location = new System.Drawing.Point(0, 0);
            this.layout.Name = "layout";
            this.layout.Padding = new System.Windows.Forms.Padding(10);
            this.layout.RowCount = 5;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.layout.Size = new System.Drawing.Size(450, 250);
            this.layout.TabIndex = 0;

            // lblName
            this.lblName.Text = "Название букета:";
            this.lblName.Location = new System.Drawing.Point(13, 10);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(120, 30);
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // txtName
            this.txtName.Location = new System.Drawing.Point(160, 13);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(250, 22);

            // lblWrapping
            this.lblWrapping.Text = "Тип упаковки:";
            this.lblWrapping.Location = new System.Drawing.Point(13, 45);
            this.lblWrapping.Name = "lblWrapping";
            this.lblWrapping.Size = new System.Drawing.Size(120, 30);
            this.lblWrapping.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // txtWrapping
            this.txtWrapping.Location = new System.Drawing.Point(160, 48);
            this.txtWrapping.Name = "txtWrapping";
            this.txtWrapping.Size = new System.Drawing.Size(250, 22);

            // lblPrice
            this.lblPrice.Text = "Цена (руб):";
            this.lblPrice.Location = new System.Drawing.Point(13, 80);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(120, 30);
            this.lblPrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // numPrice
            this.numPrice.Location = new System.Drawing.Point(160, 83);
            this.numPrice.Name = "numPrice";
            this.numPrice.Size = new System.Drawing.Size(120, 22);
            this.numPrice.Minimum = 0;
            this.numPrice.Maximum = 100000;
            this.numPrice.DecimalPlaces = 2;

            // lblFlowerCount
            this.lblFlowerCount.Text = "Количество цветов:";
            this.lblFlowerCount.Location = new System.Drawing.Point(13, 115);
            this.lblFlowerCount.Name = "lblFlowerCount";
            this.lblFlowerCount.Size = new System.Drawing.Size(120, 30);
            this.lblFlowerCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // numFlowerCount
            this.numFlowerCount.Location = new System.Drawing.Point(160, 118);
            this.numFlowerCount.Name = "numFlowerCount";
            this.numFlowerCount.Size = new System.Drawing.Size(120, 22);
            this.numFlowerCount.Minimum = 1;
            this.numFlowerCount.Maximum = 100;
            this.numFlowerCount.Value = 1;

            // buttonPanel
            this.buttonPanel.Controls.Add(this.btnCancel);
            this.buttonPanel.Controls.Add(this.btnOK);
            this.buttonPanel.Location = new System.Drawing.Point(13, 155);
            this.buttonPanel.Name = "buttonPanel";
            this.buttonPanel.Size = new System.Drawing.Size(400, 40);
            this.buttonPanel.FlowDirection = FlowDirection.RightToLeft;

            // btnCancel
            this.btnCancel.Text = "Отмена";
            this.btnCancel.DialogResult = DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(320, 3);
            this.btnCancel.Size = new System.Drawing.Size(80, 30);

            // btnOK
            this.btnOK.Text = "OK";
            this.btnOK.DialogResult = DialogResult.OK;
            this.btnOK.Location = new System.Drawing.Point(234, 3);
            this.btnOK.Size = new System.Drawing.Size(80, 30);
            this.btnOK.Click += BtnOK_Click;

            // BouquetEditForm
            this.ClientSize = new System.Drawing.Size(450, 250);
            this.Controls.Add(this.layout);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "BouquetEditForm";

            this.layout.ResumeLayout(false);
            this.layout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFlowerCount)).EndInit();
            this.buttonPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void LoadBouquetData()
        {
            txtName.Text = bouquet.Name;
            txtWrapping.Text = bouquet.WrappingType;
            numPrice.Value = (decimal)bouquet.Price;
            numFlowerCount.Value = bouquet.FlowerCount;
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название букета", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtWrapping.Text))
            {
                MessageBox.Show("Введите тип упаковки", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }

            bouquet.Name = txtName.Text;
            bouquet.WrappingType = txtWrapping.Text;
            bouquet.Price = (double)numPrice.Value;
            bouquet.FlowerCount = (int)numFlowerCount.Value;
        }
    }
}