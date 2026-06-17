using System;
using System.Windows.Forms;
using Supermarket.Shared.Models;

namespace Supermarket.Client
{
    public partial class CustomerEditForm : Form
    {
        public Customer Customer { get; private set; }

        public CustomerEditForm(Customer customer = null)
        {
            InitializeComponent();
            if (customer != null)
            {
                Customer = customer;
                txtFullName.Text = customer.FullName;
                txtPhone.Text = customer.Phone;
            }
            else
            {
                Customer = new Customer();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО клиента", "Ошибка");
                return;
            }

            Customer.FullName = txtFullName.Text.Trim();
            Customer.Phone = txtPhone.Text.Trim();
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