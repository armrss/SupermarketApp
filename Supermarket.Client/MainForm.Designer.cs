namespace Supermarket.Client
{
    partial class MainForm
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
            btnProducts = new Button();
            btnClients = new Button();
            btnStockIn = new Button();
            btnStockOut = new Button();
            btnUsers = new Button();
            label1 = new Label();
            btnChangeRole = new Button();
            SuspendLayout();
            // 
            // btnProducts
            // 
            btnProducts.Location = new Point(92, 54);
            btnProducts.Name = "btnProducts";
            btnProducts.Size = new Size(103, 23);
            btnProducts.TabIndex = 0;
            btnProducts.Text = "Товары";
            btnProducts.UseVisualStyleBackColor = true;
            btnProducts.Click += btnProducts_Click;
            // 
            // btnClients
            // 
            btnClients.Location = new Point(92, 83);
            btnClients.Name = "btnClients";
            btnClients.Size = new Size(103, 23);
            btnClients.TabIndex = 1;
            btnClients.Text = "Клиенты";
            btnClients.UseVisualStyleBackColor = false;
            btnClients.Click += btnClients_Click;
            // 
            // btnStockIn
            // 
            btnStockIn.Location = new Point(92, 112);
            btnStockIn.Name = "btnStockIn";
            btnStockIn.Size = new Size(103, 23);
            btnStockIn.TabIndex = 2;
            btnStockIn.Text = "Приход";
            btnStockIn.UseVisualStyleBackColor = true;
            btnStockIn.Click += btnStockIn_Click;
            // 
            // btnStockOut
            // 
            btnStockOut.Location = new Point(92, 141);
            btnStockOut.Name = "btnStockOut";
            btnStockOut.Size = new Size(103, 23);
            btnStockOut.TabIndex = 3;
            btnStockOut.Text = "Расход";
            btnStockOut.UseVisualStyleBackColor = true;
            btnStockOut.Click += btnStockOut_Click;
            // 
            // btnUsers
            // 
            btnUsers.Location = new Point(92, 170);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(103, 23);
            btnUsers.TabIndex = 4;
            btnUsers.Text = "Пользователи";
            btnUsers.UseVisualStyleBackColor = true;
            btnUsers.Click += btnUsers_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(92, 21);
            label1.Name = "label1";
            label1.Size = new Size(123, 15);
            label1.TabIndex = 5;
            label1.Text = "Выберите категорию";
            // 
            // btnChangeRole
            // 
            btnChangeRole.Location = new Point(12, 233);
            btnChangeRole.Name = "btnChangeRole";
            btnChangeRole.Size = new Size(110, 23);
            btnChangeRole.TabIndex = 6;
            btnChangeRole.Text = "Сменить уч.зап.";
            btnChangeRole.UseVisualStyleBackColor = true;
            btnChangeRole.Click += btnChangeRole_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(315, 258);
            Controls.Add(btnChangeRole);
            Controls.Add(label1);
            Controls.Add(btnUsers);
            Controls.Add(btnStockOut);
            Controls.Add(btnStockIn);
            Controls.Add(btnClients);
            Controls.Add(btnProducts);
            Name = "MainForm";
            Text = "Категории";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnProducts;
        private Button btnClients;
        private Button btnStockIn;
        private Button btnStockOut;
        private Button btnUsers;
        private Label label1;
        private Button btnChangeRole;
    }
}