using Newtonsoft.Json;
using Supermarket.Shared.DTO;
using System;
using System.Text;
using System.Windows.Forms;
using System.Net.Http;

namespace Supermarket.Client
{
    public partial class MainForm : Form
    {
        private readonly string _userRole;
        private readonly string _apiBaseUrl;
       

        public MainForm(string userRole, string apiBaseUrl)
        {
            InitializeComponent();
            _userRole = userRole;
            _apiBaseUrl = apiBaseUrl;

            // Настройка видимости кнопок по роли
            if (_userRole != "Admin")
            {
                btnUsers.Visible = false;
                btnStockIn.Visible = false;
                btnStockOut.Visible = false;
                btnClients.Visible = false;
            }
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            var productsForm = new ProductsForm();
            productsForm.ShowDialog();
        }

        private void btnClients_Click(object sender, EventArgs e)
        {
            var clientsForm = new ClientsForm(_apiBaseUrl);
            clientsForm.ShowDialog();
        }

        private void btnStockIn_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Приход товаров будет позже", "Инфо");
        }

        private void btnStockOut_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Расход товаров будет позже", "Инфо");
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            var usersForm = new UsersForm(_apiBaseUrl);
            usersForm.ShowDialog();
        }

        private async void btnChangeRole_Click(object sender, EventArgs e)
        {
            // Открываем форму входа
            var loginForm = new LoginForm(_apiBaseUrl);
            if (loginForm.ShowDialog() == DialogResult.OK && loginForm.IsAuthenticated)
            {
                string newRole = loginForm.UserRole;
                // Скрываем текущую главную форму
                this.Hide();
                // Создаём новую главную форму с новой ролью
                var newMainForm = new MainForm(newRole, _apiBaseUrl);
                // Показываем новую форму как модальное окно
                newMainForm.ShowDialog();
                // После закрытия новой формы выходим из приложения
                Application.Exit();
            }
        }
    }
}