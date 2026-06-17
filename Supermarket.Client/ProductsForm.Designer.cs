namespace Supermarket.Client
{
    partial class ProductsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dataGridProducts = new DataGridView();
            txtSearchName = new TextBox();
            cmbCategory = new ComboBox();
            txtMinPrice = new TextBox();
            txtMaxPrice = new TextBox();
            btnSearch = new Button();
            contextMenuStrip1 = new ContextMenuStrip(components);
            groupBox1 = new GroupBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridProducts).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridProducts
            // 
            dataGridProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridProducts.Location = new Point(364, 12);
            dataGridProducts.Name = "dataGridProducts";
            dataGridProducts.Size = new Size(414, 239);
            dataGridProducts.TabIndex = 0;
            // 
            // txtSearchName
            // 
            txtSearchName.Location = new Point(127, 47);
            txtSearchName.Name = "txtSearchName";
            txtSearchName.Size = new Size(151, 23);
            txtSearchName.TabIndex = 1;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(0, 47);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(121, 23);
            cmbCategory.TabIndex = 2;
            // 
            // txtMinPrice
            // 
            txtMinPrice.Location = new Point(6, 126);
            txtMinPrice.Name = "txtMinPrice";
            txtMinPrice.Size = new Size(100, 23);
            txtMinPrice.TabIndex = 3;
            // 
            // txtMaxPrice
            // 
            txtMaxPrice.Location = new Point(8, 155);
            txtMaxPrice.Name = "txtMaxPrice";
            txtMaxPrice.Size = new Size(98, 23);
            txtMaxPrice.TabIndex = 4;
            txtMaxPrice.TextChanged += txtMaxPrice_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(119, 195);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 5;
            btnSearch.Text = "Поиск";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(cmbCategory);
            groupBox1.Controls.Add(txtMaxPrice);
            groupBox1.Controls.Add(txtSearchName);
            groupBox1.Controls.Add(txtMinPrice);
            groupBox1.Controls.Add(btnSearch);
            groupBox1.Location = new Point(4, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(354, 224);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            groupBox1.Text = "Поиск товаров";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(112, 158);
            label5.Name = "label5";
            label5.Size = new Size(68, 15);
            label5.TabIndex = 8;
            label5.Text = "Макс. цена";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(112, 129);
            label4.Name = "label4";
            label4.Size = new Size(64, 15);
            label4.TabIndex = 7;
            label4.Text = "Мин. цена";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(0, 97);
            label3.Name = "label3";
            label3.Size = new Size(88, 15);
            label3.TabIndex = 6;
            label3.Text = "Поиск по цене";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(127, 29);
            label2.Name = "label2";
            label2.Size = new Size(119, 15);
            label2.TabIndex = 4;
            label2.Text = "Поиск по названию:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 29);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 3;
            label1.Text = "Категория";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(10, 273);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 13;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(91, 273);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(75, 23);
            btnEdit.TabIndex = 14;
            btnEdit.Text = "Изменить";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(175, 273);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 15;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // ProductsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(groupBox1);
            Controls.Add(dataGridProducts);
            Name = "ProductsForm";
            Text = "Поиск товара";
            Load += ProductsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridProducts).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridProducts;
        private TextBox txtSearchName;
        private ComboBox cmbCategory;
        private TextBox txtMinPrice;
        private TextBox txtMaxPrice;
        private Button btnSearch;
        private ContextMenuStrip contextMenuStrip1;
        private GroupBox groupBox1;
        private Label label2;
        private Label label1;
        private Label label3;
        private Label label5;
        private Label label4;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
    }
}