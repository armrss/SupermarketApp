using System;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;
using Supermarket.Shared.DTO;

namespace Supermarket.Client
{
    public partial class LoginForm : Form
    {
       // private int _userId;
       // public int UserId => _userId;
        private readonly HttpClient _httpClient;
        private readonly string _apiBaseUrl;
        private bool _isAuthenticated;
        private string _userRole;

        public bool IsAuthenticated => _isAuthenticated;
        public string UserRole => _userRole;

        public LoginForm(string apiBaseUrl)
        {
            InitializeComponent();
            _apiBaseUrl = apiBaseUrl;
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(_apiBaseUrl);
            _isAuthenticated = false;
            _userRole = "";
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            // Проверка, что поля не пустые
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка");
                return;
            }

            var request = new LoginRequest
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text
            };
            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync("Auth/login", content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var authResponse = JsonConvert.DeserializeObject<AuthResponse>(responseBody);
                    if (authResponse.Success)
                    {
                        _isAuthenticated = true;
                        _userRole = authResponse.Role;
                       // _userId = authResponse.UserId;
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    else
                    {
                        MessageBox.Show(authResponse.Message, "Ошибка входа");
                    }
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    // Попытка получить сообщение из тела ответа
                    try
                    {
                        var authResponse = JsonConvert.DeserializeObject<AuthResponse>(responseBody);
                        MessageBox.Show(authResponse?.Message ?? "Неверный логин или пароль", "Ошибка входа");
                    }
                    catch
                    {
                        MessageBox.Show("Неверный логин или пароль", "Ошибка входа");
                    }
                }
                else
                {
                    MessageBox.Show($"Сервер вернул ошибку: {response.StatusCode}\n{responseBody}", "Ошибка");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось соединиться с сервером: {ex.Message}", "Ошибка");
            }
        }



    }
}