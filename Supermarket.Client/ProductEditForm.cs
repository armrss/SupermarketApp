using System;
using System.Windows.Forms;
using Supermarket.Shared.Models;

namespace Supermarket.Client
{
    public partial class ProductEditForm : Form
    {
        public Product Product { get; private set; }

        // Режим редактирования: передаём существующий товар
        public ProductEditForm(Product product = null)
        {
            InitializeComponent();
            btnSave.Click += btnSave_Click; 
            btnCancel.Click += btnCancel_Click; 
            LoadCategories();
            if (product != null)
            {
                // Редактирование
                Product = product;
                txtName.Text = product.Name;
                cmbCategory.SelectedItem = product.Category;
                txtPrice.Text = product.Price.ToString();
                txtStock.Text = product.Stock.ToString();
            }
            else
            {
                // Новый товар
                Product = new Product();
                cmbCategory.SelectedIndex = 0;
            }
        }

        private void LoadCategories()
        {
            cmbCategory.Items.AddRange(new string[]
            {
                "Продукты",
                "Бытовая химия",
                "Напитки",
                "Товары для дома"
            });
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Кнопка Сохранить сработала", "Тест");
            // Валидация
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название товара", "Ошибка");
                return;
            }
            if (cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию", "Ошибка");
                return;
            }
            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Введите корректную цену", "Ошибка");
                return;
            }
            if (!double.TryParse(txtStock.Text, out double stock) || stock < 0)
            {
                MessageBox.Show("Введите корректное количество", "Ошибка");
                return;
            }

            Product.Name = txtName.Text.Trim();
            Product.Category = cmbCategory.SelectedItem.ToString();
            Product.Price = price;
            Product.Stock = stock;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        
    }
}