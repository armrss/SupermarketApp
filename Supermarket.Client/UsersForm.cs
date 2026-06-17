using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;
using Supermarket.Shared.DTO;

namespace Supermarket.Client
{
    public partial class UsersForm : Form
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiBaseUrl;

        public UsersForm(string apiBaseUrl)
        {
            InitializeComponent();
            _apiBaseUrl = apiBaseUrl;
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(_apiBaseUrl);
            LoadUsers();
        }

        private async void LoadUsers()
        {
            try
            {
                var response = await _httpClient.GetAsync("Users");
                var json = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    var users = JsonConvert.DeserializeObject<List<UserDto>>(json);
                    dgvUsers.DataSource = null;
                    dgvUsers.DataSource = users;
                    dgvUsers.AutoGenerateColumns = true;
                    if (dgvUsers.Columns.Contains("Id"))
                        dgvUsers.Columns["Id"].Visible = false;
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

        private async void btnAddUser_Click(object sender, EventArgs e)
        {
            var editForm = new UserEditForm();
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                var payload = new { username = editForm.Username, password = editForm.Password, role = editForm.Role };
                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("Users", content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Пользователь добавлен", "Успех");
                    LoadUsers();
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Ошибка: {response.StatusCode}\n{error}");
                }
            }
        }

        private async void btnEditUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Выберите пользователя");
                return;
            }
            var selected = (UserDto)dgvUsers.CurrentRow.DataBoundItem;
            var editForm = new UserEditForm(selected.Username, selected.Role, true);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                var payload = new { username = editForm.Username, role = editForm.Role };
                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"Users/{selected.Id}", content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Пользователь обновлён", "Успех");
                    LoadUsers();
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Ошибка: {response.StatusCode}\n{error}");
                }
            }
        }

        private async void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Выберите пользователя");
                return;
            }
            var selected = (UserDto)dgvUsers.CurrentRow.DataBoundItem;
            if (MessageBox.Show($"Удалить пользователя {selected.Username}?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var response = await _httpClient.DeleteAsync($"Users/{selected.Id}");
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Пользователь удалён", "Успех");
                    LoadUsers();
                }
                else
                {
                    MessageBox.Show($"Ошибка: {response.StatusCode}");
                }
            }
        }

        private async void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Выберите пользователя");
                return;
            }
            var selected = (UserDto)dgvUsers.CurrentRow.DataBoundItem;
            var form = new ChangePasswordForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                var payload = new { newPassword = form.NewPassword };
                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"Users/{selected.Id}/password", content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Пароль изменён", "Успех");
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Ошибка: {response.StatusCode}\n{error}");
                }
            }
        }
    }
}