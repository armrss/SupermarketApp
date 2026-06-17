using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Windows.Forms;
using Newtonsoft.Json;
using Supermarket.Shared.Models;
using System.Text;

namespace Supermarket.Client
{
    public partial class ProductsForm : Form
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiBaseUrl = "http://localhost:5161/api/";

        public ProductsForm()
        {
            InitializeComponent();
            btnAdd.Click += btnAdd_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;

            // Заполнение выпадающего списка категорий
            cmbCategory.Items.AddRange(new string[] {
    "",
    "Продукты",
    "Бытовая химия",
    "Напитки",
    "Товары для дома"
});
            cmbCategory.SelectedIndex = 0; // выбрана пустая строка (все категории)
            dataGridProducts.AutoGenerateColumns = true;
            try
            {
                btnSearch.Click += btnSearch_Click;
                _httpClient = new HttpClient();
                _httpClient.BaseAddress = new Uri(_apiBaseUrl);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка в конструкторе: {ex.Message}\n{ex.StackTrace}");
            }
        }

        private async void LoadProducts()
        {
            try
            {
                // 1. Показываем полный URL, который используется
                string relativeUrl = "/Products";
                string fullUrl = _httpClient.BaseAddress?.ToString() + relativeUrl.TrimStart('/');
                // MessageBox.Show($"1. Вызов API: {fullUrl}", "Отладка");

                // 2. Выполняем запрос
                //var response = await _httpClient.GetAsync(relativeUrl);
                var response = await _httpClient.GetAsync("http://localhost:5161/api/Products");
                var json = await response.Content.ReadAsStringAsync();

                // 3. Показываем ответ
                //MessageBox.Show($"2. Статус: {response.StatusCode}\nДанные:\n{json}", "Отладка");

                if (response.IsSuccessStatusCode)
                {
                    var products = JsonConvert.DeserializeObject<List<Product>>(json);
                    //MessageBox.Show($"3. Успешно! В списке {products?.Count ?? 0} товаров.", "Отладка");

                    if (products != null && products.Any())
                    {
                        dataGridProducts.DataSource = null;
                        dataGridProducts.DataSource = products;
                        dataGridProducts.Refresh();
                        //MessageBox.Show($"4. DataGridView получил {dataGridProducts.Rows.Count} строк.", "Отладка");
                    }
                    else
                    {
                        // MessageBox.Show("4. Список продуктов оказался пустым.", "Отладка");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}\n\n{ex.StackTrace}", "Критическая ошибка!");
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                // Кодируем параметры, чтобы избежать проблем с русскими символами
                var name = Uri.EscapeDataString(txtSearchName.Text);
                var category = Uri.EscapeDataString(cmbCategory.SelectedItem?.ToString() ?? "");
                var minPrice = txtMinPrice.Text;
                var maxPrice = txtMaxPrice.Text;

                // Убираем лишний слеш из базового адреса и формируем URL вручную
                string baseUrl = _apiBaseUrl.TrimEnd('/');
                string url = $"{baseUrl}/Products/search?name={name}&category={category}&minPrice={minPrice}&maxPrice={maxPrice}";

                MessageBox.Show($"Поиск URL: {url}"); // можно оставить для отладки, потом убрать

                var response = await _httpClient.GetAsync(url);
                var json = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"Статус: {response.StatusCode}\nДанные:\n{json}"); // потом убрать

                if (response.IsSuccessStatusCode)
                {
                    var products = JsonConvert.DeserializeObject<List<Product>>(json);
                    dataGridProducts.DataSource = null;
                    dataGridProducts.DataSource = products;
                }
                else
                {
                    MessageBox.Show($"Ошибка: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Исключение: {ex.Message}");
            }
        }

        // Добавление нового товара
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            var editForm = new ProductEditForm();
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                var newProduct = editForm.Product;
                var json = JsonConvert.SerializeObject(newProduct);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                // Формируем полный URL и показываем
                string fullUrl = _apiBaseUrl.TrimEnd('/') + "/Products";
               // MessageBox.Show($"POST URL: {fullUrl}");

                var response = await _httpClient.PostAsync(fullUrl, content);
                var responseBody = await response.Content.ReadAsStringAsync();
               // MessageBox.Show($"Статус: {response.StatusCode}\nТело: {responseBody}");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Товар добавлен", "Успех");
                    LoadProducts();
                }
                else
                {
                    MessageBox.Show($"Ошибка добавления: {response.StatusCode}\n{responseBody}", "Ошибка");
                }
            }
        }

        // Редактирование выбранного товара
        private async void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridProducts.CurrentRow == null)
            {
                MessageBox.Show("Выберите товар для редактирования", "Внимание");
                return;
            }
            var selectedProduct = (Product)dataGridProducts.CurrentRow.DataBoundItem;
            var editForm = new ProductEditForm(selectedProduct);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                var updatedProduct = editForm.Product;
                var json = JsonConvert.SerializeObject(updatedProduct);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                string fullUrl = _apiBaseUrl.TrimEnd('/') + $"/Products/{updatedProduct.Id}";
               // MessageBox.Show($"PUT URL: {fullUrl}");

                var response = await _httpClient.PutAsync(fullUrl, content);
                var responseBody = await response.Content.ReadAsStringAsync();
               // MessageBox.Show($"Статус: {response.StatusCode}\nТело: {responseBody}");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Товар обновлён", "Успех");
                    LoadProducts();
                }
                else
                {
                    MessageBox.Show($"Ошибка обновления: {response.StatusCode}\n{responseBody}", "Ошибка");
                }
            }
        }

        // Удаление товара
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridProducts.CurrentRow == null)
            {
                MessageBox.Show("Выберите товар для удаления", "Внимание");
                return;
            }
            var selectedProduct = (Product)dataGridProducts.CurrentRow.DataBoundItem;
            var result = MessageBox.Show($"Удалить товар \"{selectedProduct.Name}\"?", "Подтверждение",
                                         MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                string fullUrl = _apiBaseUrl.TrimEnd('/') + $"/Products/{selectedProduct.Id}";
               // MessageBox.Show($"DELETE URL: {fullUrl}");

                var response = await _httpClient.DeleteAsync(fullUrl);
                var responseBody = await response.Content.ReadAsStringAsync();
               // MessageBox.Show($"Статус: {response.StatusCode}\nТело: {responseBody}");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Товар удалён", "Успех");
                    LoadProducts();
                }
                else
                {
                    MessageBox.Show($"Ошибка удаления: {response.StatusCode}\n{responseBody}", "Ошибка");
                }
            }
        }

        private void ProductsForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка в Load: {ex.Message}");
            }
        }

        private void txtMaxPrice_TextChanged(object sender, EventArgs e)
        {

        }
    }
}