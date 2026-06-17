using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;
using Supermarket.Shared.Models;

namespace Supermarket.Client
{
    public partial class ClientsForm : Form
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiBaseUrl;

        public ClientsForm(string apiBaseUrl)
        {
            InitializeComponent();
            _apiBaseUrl = apiBaseUrl;
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(_apiBaseUrl);
            btnAddClient.Click += btnAddClient_Click;
            btnEditClient.Click += btnEditClient_Click;
            btnDeleteClient.Click += btnDeleteClient_Click;
            LoadClients();
        }

        private async void LoadClients()
        {
            try
            {
                var response = await _httpClient.GetAsync("Customers");
                var json = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    var customers = JsonConvert.DeserializeObject<List<Customer>>(json);
                    dgvClients.DataSource = null;
                    dgvClients.DataSource = customers;
                    dgvClients.AutoGenerateColumns = true;
                    if (dgvClients.Columns.Contains("Id"))
                        dgvClients.Columns["Id"].Visible = false;
                }
                else
                {
                    MessageBox.Show($"Ошибка загрузки: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private async void btnAddClient_Click(object sender, EventArgs e)
        {
            // 1. Создаём форму редактирования
            var editForm = new CustomerEditForm();
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                var newCustomer = editForm.Customer;

                // 2. Показываем, что мы собираемся отправить
               // MessageBox.Show($"Отправляем клиента:\n{newCustomer.FullName}, {newCustomer.Phone}", "Отладка");

                // 3. Сериализуем в JSON
                var json = JsonConvert.SerializeObject(newCustomer);
               // MessageBox.Show($"JSON тела запроса:\n{json}", "Отладка");

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // 4. Формируем полный URL для запроса
                string fullUrl = _httpClient.BaseAddress + "Customers";
               // MessageBox.Show($"POST URL: {fullUrl}", "Отладка");

                // 5. Выполняем запрос
                var response = await _httpClient.PostAsync("Customers", content);
                var responseBody = await response.Content.ReadAsStringAsync();

                // 6. Показываем статус и тело ответа
               // MessageBox.Show($"Статус: {response.StatusCode}\nТело ответа:\n{responseBody}", "Отладка");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Клиент добавлен", "Успех");
                    LoadClients();
                }
                else
                {
                    MessageBox.Show($"Ошибка добавления: {response.StatusCode}\n{responseBody}", "Ошибка");
                }
            }
            else
            {
                MessageBox.Show("Диалог редактирования отменён", "Отладка");
            }
        }

        private async void btnEditClient_Click(object sender, EventArgs e)
        {
            if (dgvClients.CurrentRow == null)
            {
                MessageBox.Show("Выберите клиента для редактирования");
                return;
            }
            var selected = (Customer)dgvClients.CurrentRow.DataBoundItem;
            var editForm = new CustomerEditForm(selected);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                var updated = editForm.Customer;
                var json = JsonConvert.SerializeObject(updated);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"Customers/{updated.Id}", content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Клиент обновлён", "Успех");
                    LoadClients();
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Ошибка: {response.StatusCode}\n{error}");
                }
            }
        }

        private async void btnDeleteClient_Click(object sender, EventArgs e)
        {
            if (dgvClients.CurrentRow == null)
            {
                MessageBox.Show("Выберите клиента для удаления");
                return;
            }
            var selected = (Customer)dgvClients.CurrentRow.DataBoundItem;
            if (MessageBox.Show($"Удалить клиента {selected.FullName}?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var response = await _httpClient.DeleteAsync($"Customers/{selected.Id}");
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Клиент удалён", "Успех");
                    LoadClients();
                }
                else
                {
                    MessageBox.Show($"Ошибка: {response.StatusCode}");
                }
            }
        }
    }
}