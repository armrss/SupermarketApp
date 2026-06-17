using System;
using System.Windows.Forms;

namespace Supermarket.Client
{
    public partial class UserEditForm : Form
    {
        public string Username { get; private set; }
        public string Password { get; private set; }
        public string Role { get; private set; }
        public bool IsEditMode { get; private set; }

        public UserEditForm(string currentUsername = "", string currentRole = "", bool isEdit = false)
        {
            InitializeComponent();
            IsEditMode = isEdit;
            cmbRole.Items.AddRange(new string[] { "Admin", "Cashier" });
            if (isEdit)
            {
                txtUsername.Text = currentUsername;
                txtPassword.Visible = false;
                //LabelPassword.Visible = false;
                Text = "Редактирование пользователя";
                cmbRole.SelectedItem = currentRole;
            }
            else
            {
                Text = "Добавление пользователя";
                cmbRole.SelectedIndex = 0;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Введите логин", "Ошибка");
                return;
            }
            if (!IsEditMode && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите пароль", "Ошибка");
                return;
            }
            Username = txtUsername.Text.Trim();
            Password = txtPassword.Text.Trim();
            Role = cmbRole.SelectedItem?.ToString() ?? "Cashier";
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